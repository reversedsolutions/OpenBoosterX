namespace BoosterX.Core;

internal static class CharHelper2
{
	public static char ResolveChar(this BoosterXOptionKind40 boosterXOptionKind40)
	{
		return boosterXOptionKind40 switch
		{
			(BoosterXOptionKind40)0 => 'I', 
			(BoosterXOptionKind40)1 => 'U', 
			(BoosterXOptionKind40)2 => 'M', 
			(BoosterXOptionKind40)3 => 'G', 
			(BoosterXOptionKind40)4 => 'A', 
			(BoosterXOptionKind40)5 => 'P', 
			(BoosterXOptionKind40)6 => 'C', 
			(BoosterXOptionKind40)7 => 'g', 
			(BoosterXOptionKind40)8 => 'T', 
			(BoosterXOptionKind40)10 => 'a', 
			_ => '?', 
		};
	}
}
