namespace BoosterX.Core;

internal interface ISourcesModelProvider : ICpuCapabilitiesSection
{
	SourcesModel2 GetSourcesModel2();
}
