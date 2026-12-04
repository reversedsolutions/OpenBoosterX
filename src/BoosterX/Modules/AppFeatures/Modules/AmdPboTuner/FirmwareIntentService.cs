using System.IO;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class FirmwareIntentService
{
	private MarkerService _markerService = new MarkerService();

	private RuntimeSessionService _runtimeSessionService = new RuntimeSessionService();

	private CoRuntimeSessionService _coRuntimeSessionService = new CoRuntimeSessionService();

	private SessionService _sessionService = new SessionService();

	private ActiveSessionService _activeSessionService = new ActiveSessionService();

	private IMarker _marker;

	private IMarker _marker2;

	private SchemaVersionService _schemaVersionService;

	internal MarkerService GetMarkerService()
	{
		return _markerService;
	}

	internal void SetMarkerService(MarkerService markerService)
	{
		_markerService = markerService;
	}

	internal RuntimeSessionService GetRuntimeSessionService()
	{
		return _runtimeSessionService;
	}

	internal void SetRuntimeSessionService(RuntimeSessionService runtimeSessionService)
	{
		_runtimeSessionService = runtimeSessionService;
	}

	internal CoRuntimeSessionService GetCoRuntimeSessionService()
	{
		return _coRuntimeSessionService;
	}

	internal void SetCoRuntimeSessionService(CoRuntimeSessionService coRuntimeSessionService)
	{
		_coRuntimeSessionService = coRuntimeSessionService;
	}

	internal SessionService GetSessionService()
	{
		return _sessionService;
	}

	internal void SetSessionService(SessionService sessionService)
	{
		_sessionService = sessionService;
	}

	internal ActiveSessionService GetActiveSessionService()
	{
		return _activeSessionService;
	}

	internal void SetActiveSessionService(ActiveSessionService activeSessionService)
	{
		_activeSessionService = activeSessionService;
	}

	internal IMarker GetMarker()
	{
		return _marker;
	}

	internal void SetIMarker(IMarker marker)
	{
		_marker = marker;
	}

	internal IMarker GetMarker2()
	{
		return _marker2;
	}

	internal void SetIMarker2(IMarker marker)
	{
		_marker2 = marker;
	}

	internal SchemaVersionService GetSchemaVersionService()
	{
		return _schemaVersionService;
	}

	internal void SetSchemaVersionService(SchemaVersionService schemaVersionService)
	{
		_schemaVersionService = schemaVersionService;
	}

	internal static string GetText()
	{
		return Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner", "firmware-intent.json");
	}

	internal static FirmwareIntentService Create()
	{
		FirmwareIntentService firmwareIntentService = new FirmwareIntentService();
		firmwareIntentService.SetIMarker(new MarkerService2());
		firmwareIntentService.SetIMarker2(MarkerHelper.CreateMarkerService2());
		firmwareIntentService.SetSchemaVersionService(new SchemaVersionService(GetText()));
		return firmwareIntentService;
	}
}
