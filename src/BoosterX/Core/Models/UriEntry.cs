using System;

namespace BoosterX.Core;

public sealed class UriEntry
{
	public string Text;

	public Uri Uri;

	public BoosterXOptionKind8 BoosterXOptionKind8;

	public Blob_versionDto Blob_versionDto;

	public string Text2;

	public string Text3;

	public string Text4;

	public string Text5;

	public long Length;

	public UriEntry(string value, Uri uri, BoosterXOptionKind8 boosterXOptionKind8, Blob_versionDto blob_versionDto, string text4, string text5 = null)
	{
		Text = value;
		Uri = uri;
		BoosterXOptionKind8 = boosterXOptionKind8;
		Blob_versionDto = blob_versionDto;
		Text2 = text4;
		Text3 = text5;
	}
}
