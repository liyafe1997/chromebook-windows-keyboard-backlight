/*++

Module Name:

    queue.c

Abstract:

    This file contains the queue entry points and callbacks.

Environment:

    Kernel-mode Driver Framework

--*/

#include "driver.h"
#include <acpiioct.h>
#include "queue.tmh"

#define CROS_ACPI_KBDLIGHT_MAX_LEVEL 100
#define CROS_ACPI_EVAL_OUTPUT_BUFFER_SIZE 128

static
NTSTATUS
CrosAcpiKeyboardLightSendAcpiEvalMethod(
    _In_ WDFDEVICE Device,
    _In_reads_bytes_(InputBufferLength) PVOID InputBuffer,
    _In_ size_t InputBufferLength,
    _Out_writes_bytes_opt_(OutputBufferLength) PVOID OutputBuffer,
    _In_ size_t OutputBufferLength,
    _Out_opt_ PULONG_PTR BytesReturned
    )
{
    WDFIOTARGET ioTarget;
    WDF_MEMORY_DESCRIPTOR inputDescriptor;
    WDF_MEMORY_DESCRIPTOR outputDescriptor;
    PWDF_MEMORY_DESCRIPTOR outputDescriptorPointer;

    ioTarget = WdfDeviceGetIoTarget(Device);
    WDF_MEMORY_DESCRIPTOR_INIT_BUFFER(&inputDescriptor, InputBuffer, (ULONG)InputBufferLength);

    outputDescriptorPointer = NULL;
    if ((OutputBuffer != NULL) && (OutputBufferLength != 0)) {
        WDF_MEMORY_DESCRIPTOR_INIT_BUFFER(&outputDescriptor, OutputBuffer, (ULONG)OutputBufferLength);
        outputDescriptorPointer = &outputDescriptor;
    }

    return WdfIoTargetSendIoctlSynchronously(
        ioTarget,
        NULL,
        IOCTL_ACPI_EVAL_METHOD,
        &inputDescriptor,
        outputDescriptorPointer,
        NULL,
        BytesReturned);
}

static
NTSTATUS
CrosAcpiKeyboardLightReadBrightness(
    _In_ WDFDEVICE Device,
    _Out_ PULONG Level
    )
{
    ACPI_EVAL_INPUT_BUFFER inputBuffer;
    UCHAR outputBuffer[CROS_ACPI_EVAL_OUTPUT_BUFFER_SIZE];
    PACPI_EVAL_OUTPUT_BUFFER evalOutput;
    PACPI_METHOD_ARGUMENT argument;
    ULONG_PTR bytesReturned;
    ULONG minimumOutputSize;
    NTSTATUS status;

    RtlZeroMemory(&inputBuffer, sizeof(inputBuffer));
    RtlZeroMemory(outputBuffer, sizeof(outputBuffer));

    inputBuffer.Signature = ACPI_EVAL_INPUT_BUFFER_SIGNATURE;
    RtlCopyMemory(inputBuffer.MethodName, "KBQC", sizeof(inputBuffer.MethodName));
    minimumOutputSize = (ULONG)FIELD_OFFSET(ACPI_EVAL_OUTPUT_BUFFER, Argument);

    bytesReturned = 0;
    status = CrosAcpiKeyboardLightSendAcpiEvalMethod(
        Device,
        &inputBuffer,
        sizeof(inputBuffer),
        outputBuffer,
        sizeof(outputBuffer),
        &bytesReturned);
    if (!NT_SUCCESS(status)) {
        TraceEvents(TRACE_LEVEL_ERROR, TRACE_QUEUE, "KBQC evaluation failed %!STATUS!", status);
        return status;
    }

    if (bytesReturned < minimumOutputSize) {
        TraceEvents(TRACE_LEVEL_ERROR, TRACE_QUEUE, "KBQC returned too little data: %Iu", bytesReturned);
        return STATUS_ACPI_INVALID_DATA;
    }

    evalOutput = (PACPI_EVAL_OUTPUT_BUFFER)outputBuffer;
    if ((evalOutput->Signature != ACPI_EVAL_OUTPUT_BUFFER_SIGNATURE) ||
        (evalOutput->Count < 1) ||
        (evalOutput->Length < minimumOutputSize) ||
        (evalOutput->Length > bytesReturned)) {
        TraceEvents(
            TRACE_LEVEL_ERROR,
            TRACE_QUEUE,
            "KBQC returned invalid ACPI payload. Signature=0x%08lx Count=%lu Length=%lu",
            evalOutput->Signature,
            evalOutput->Count,
            evalOutput->Length);
        return STATUS_ACPI_INVALID_DATA;
    }

    argument = ACPI_EVAL_OUTPUT_BUFFER_ARGUMENTS_BEGIN(evalOutput);
    if ((argument->Type != ACPI_METHOD_ARGUMENT_INTEGER) ||
        (argument->DataLength < sizeof(ULONG))) {
        TraceEvents(
            TRACE_LEVEL_ERROR,
            TRACE_QUEUE,
            "KBQC returned unexpected argument. Type=%u DataLength=%u",
            argument->Type,
            argument->DataLength);
        return STATUS_ACPI_INVALID_DATA;
    }

    *Level = argument->Argument;
    return STATUS_SUCCESS;
}

static
NTSTATUS
CrosAcpiKeyboardLightWriteBrightness(
    _In_ WDFDEVICE Device,
    _In_ ULONG Level
    )
{
    ACPI_EVAL_INPUT_BUFFER_SIMPLE_INTEGER inputBuffer;

    RtlZeroMemory(&inputBuffer, sizeof(inputBuffer));

    inputBuffer.Signature = ACPI_EVAL_INPUT_BUFFER_SIMPLE_INTEGER_SIGNATURE;
    RtlCopyMemory(inputBuffer.MethodName, "KBCM", sizeof(inputBuffer.MethodName));
    inputBuffer.IntegerArgument = Level;

    return CrosAcpiKeyboardLightSendAcpiEvalMethod(
        Device,
        &inputBuffer,
        sizeof(inputBuffer),
        NULL,
        0,
        NULL);
}

#ifdef ALLOC_PRAGMA
#pragma alloc_text (PAGE, CrosAcpiKeyboardLightQueueInitialize)
#endif

NTSTATUS
CrosAcpiKeyboardLightQueueInitialize(
    _In_ WDFDEVICE Device
    )
/*++

Routine Description:

     The I/O dispatch callbacks for the frameworks device object
     are configured in this function.

     A single default I/O Queue is configured for parallel request
     processing, and a driver context memory allocation is created
     to hold our structure QUEUE_CONTEXT.

Arguments:

    Device - Handle to a framework device object.

Return Value:

    VOID

--*/
{
    WDFQUEUE queue;
    WDF_OBJECT_ATTRIBUTES queueAttributes;
    NTSTATUS status;
    WDF_IO_QUEUE_CONFIG queueConfig;

    PAGED_CODE();

    //
    // Configure a default queue so that requests that are not
    // configure-fowarded using WdfDeviceConfigureRequestDispatching to goto
    // other queues get dispatched here.
    //
    WDF_IO_QUEUE_CONFIG_INIT_DEFAULT_QUEUE(
         &queueConfig,
        WdfIoQueueDispatchParallel
        );

    queueConfig.EvtIoDeviceControl = CrosAcpiKeyboardLightEvtIoDeviceControl;
    queueConfig.EvtIoStop = CrosAcpiKeyboardLightEvtIoStop;

    WDF_OBJECT_ATTRIBUTES_INIT(&queueAttributes);
    queueAttributes.ExecutionLevel = WdfExecutionLevelPassive;

    status = WdfIoQueueCreate(
                 Device,
                 &queueConfig,
                 &queueAttributes,
                 &queue
                 );

    if(!NT_SUCCESS(status)) {
        TraceEvents(TRACE_LEVEL_ERROR, TRACE_QUEUE, "WdfIoQueueCreate failed %!STATUS!", status);
        return status;
    }

    return status;
}

VOID
CrosAcpiKeyboardLightEvtIoDeviceControl(
    _In_ WDFQUEUE Queue,
    _In_ WDFREQUEST Request,
    _In_ size_t OutputBufferLength,
    _In_ size_t InputBufferLength,
    _In_ ULONG IoControlCode
    )
/*++

Routine Description:

    This event is invoked when the framework receives IRP_MJ_DEVICE_CONTROL request.

Arguments:

    Queue -  Handle to the framework queue object that is associated with the
             I/O request.

    Request - Handle to a framework request object.

    OutputBufferLength - Size of the output buffer in bytes

    InputBufferLength - Size of the input buffer in bytes

    IoControlCode - I/O control code.

Return Value:

    VOID

--*/
{
    WDFDEVICE device;
    PKBDLIGHT_BRIGHTNESS brightness;
    ULONG level;
    NTSTATUS status;

    TraceEvents(TRACE_LEVEL_INFORMATION, 
                TRACE_QUEUE, 
                "%!FUNC! Queue 0x%p, Request 0x%p OutputBufferLength %d InputBufferLength %d IoControlCode %d", 
                Queue, Request, (int) OutputBufferLength, (int) InputBufferLength, IoControlCode);

    device = WdfIoQueueGetDevice(Queue);
    brightness = NULL;
    level = 0;
    status = STATUS_SUCCESS;

    switch (IoControlCode) {
    case IOCTL_KBDLIGHT_GET:
        status = WdfRequestRetrieveOutputBuffer(
            Request,
            sizeof(*brightness),
            (PVOID*)&brightness,
            NULL);
        if (!NT_SUCCESS(status)) {
            TraceEvents(TRACE_LEVEL_ERROR, TRACE_QUEUE, "GET output buffer retrieval failed %!STATUS!", status);
            break;
        }

        status = CrosAcpiKeyboardLightReadBrightness(device, &level);
        if (!NT_SUCCESS(status)) {
            break;
        }

        brightness->Level = level;
        WdfRequestCompleteWithInformation(Request, STATUS_SUCCESS, sizeof(*brightness));
        return;

    case IOCTL_KBDLIGHT_SET:
        status = WdfRequestRetrieveInputBuffer(
            Request,
            sizeof(*brightness),
            (PVOID*)&brightness,
            NULL);
        if (!NT_SUCCESS(status)) {
            TraceEvents(TRACE_LEVEL_ERROR, TRACE_QUEUE, "SET input buffer retrieval failed %!STATUS!", status);
            break;
        }

        level = brightness->Level;
        if (level > CROS_ACPI_KBDLIGHT_MAX_LEVEL) {
            level = CROS_ACPI_KBDLIGHT_MAX_LEVEL;
        }

        status = CrosAcpiKeyboardLightWriteBrightness(device, level);
        if (!NT_SUCCESS(status)) {
            TraceEvents(TRACE_LEVEL_ERROR, TRACE_QUEUE, "KBCM evaluation failed %!STATUS!", status);
        }
        break;

    default:
        status = STATUS_INVALID_DEVICE_REQUEST;
        TraceEvents(TRACE_LEVEL_WARNING, TRACE_QUEUE, "Unsupported IOCTL 0x%08lx", IoControlCode);
        break;
    }

    WdfRequestComplete(Request, status);
}

VOID
CrosAcpiKeyboardLightEvtIoStop(
    _In_ WDFQUEUE Queue,
    _In_ WDFREQUEST Request,
    _In_ ULONG ActionFlags
)
/*++

Routine Description:

    This event is invoked for a power-managed queue before the device leaves the working state (D0).

Arguments:

    Queue -  Handle to the framework queue object that is associated with the
             I/O request.

    Request - Handle to a framework request object.

    ActionFlags - A bitwise OR of one or more WDF_REQUEST_STOP_ACTION_FLAGS-typed flags
                  that identify the reason that the callback function is being called
                  and whether the request is cancelable.

Return Value:

    VOID

--*/
{
    TraceEvents(TRACE_LEVEL_INFORMATION, 
                TRACE_QUEUE, 
                "%!FUNC! Queue 0x%p, Request 0x%p ActionFlags %d", 
                Queue, Request, ActionFlags);

    //
    // In most cases, the EvtIoStop callback function completes, cancels, or postpones
    // further processing of the I/O request.
    //
    // Typically, the driver uses the following rules:
    //
    // - If the driver owns the I/O request, it calls WdfRequestUnmarkCancelable
    //   (if the request is cancelable) and either calls WdfRequestStopAcknowledge
    //   with a Requeue value of TRUE, or it calls WdfRequestComplete with a
    //   completion status value of STATUS_SUCCESS or STATUS_CANCELLED.
    //
    //   Before it can call these methods safely, the driver must make sure that
    //   its implementation of EvtIoStop has exclusive access to the request.
    //
    //   In order to do that, the driver must synchronize access to the request
    //   to prevent other threads from manipulating the request concurrently.
    //   The synchronization method you choose will depend on your driver's design.
    //
    //   For example, if the request is held in a shared context, the EvtIoStop callback
    //   might acquire an internal driver lock, take the request from the shared context,
    //   and then release the lock. At this point, the EvtIoStop callback owns the request
    //   and can safely complete or requeue the request.
    //
    // - If the driver has forwarded the I/O request to an I/O target, it either calls
    //   WdfRequestCancelSentRequest to attempt to cancel the request, or it postpones
    //   further processing of the request and calls WdfRequestStopAcknowledge with
    //   a Requeue value of FALSE.
    //
    // A driver might choose to take no action in EvtIoStop for requests that are
    // guaranteed to complete in a small amount of time.
    //
    // In this case, the framework waits until the specified request is complete
    // before moving the device (or system) to a lower power state or removing the device.
    // Potentially, this inaction can prevent a system from entering its hibernation state
    // or another low system power state. In extreme cases, it can cause the system
    // to crash with bugcheck code 9F.
    //

    return;
}
