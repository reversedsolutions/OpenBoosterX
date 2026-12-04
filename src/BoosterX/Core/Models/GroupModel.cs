using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class GroupModel
{
	public ushort Group { get; set; }

	public byte Index { get; set; }

	public uint? ApicId { get; set; }

	public CpuidLeaf1FMode? ApicSource { get; set; }

	public byte? ApicSmtShift { get; set; }

	public byte? ApicCoreShift { get; set; }

	public byte EfficiencyClass { get; set; }

	public int FlattenedIndex => checked(Group * 64 + Index);

	public string Label => $"G{Group}:P{Index}";
}
