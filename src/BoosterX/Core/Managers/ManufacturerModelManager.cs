using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class ManufacturerModelManager
{
	private readonly Task<ManufacturerModel> _task;

	private readonly Task<IdModelManager> _task2;

	private readonly Task<IReadOnlyList<SourceModel2>> _task3;

	private readonly Task<GuidManager4> _task4;

	private readonly Task<DisplayVersionModel> _task5;

	private readonly Task<ErrorModel2> _task6;

	private readonly SourcesModel2 _sourcesModel2;

	public ManufacturerModelManager(CancellationToken cancellationToken, SourcesModel2 sourcesModel2 = null)
	{
		_sourcesModel2 = sourcesModel2 ?? new SourcesModel2();
		_task = Task.Run((Func<ManufacturerModel>)CpuPerformanceStackHelper2.ReadRegistryValue, cancellationToken);
		_task2 = Task.Run((Func<IdModelManager>)SystemManagerHelper9.GetIdModelManager, cancellationToken);
		_task3 = Task.Run((Func<IReadOnlyList<SourceModel2>>)CpuPerformanceStackHelper.CreateSourceModel2, cancellationToken);
		_task4 = Task.Run((Func<GuidManager4>)SystemManagerHelper12.GetGuidManager4, cancellationToken);
		_task5 = Task.Run((Func<DisplayVersionModel>)CpuPerformanceStackHelper5.ReadRegistryValue, cancellationToken);
		_task6 = Task.Run((Func<ErrorModel2>)CpuPerformanceStackHelper4.GetErrorModel2, cancellationToken);
	}

	public SourcesModel2 GetSourcesModel2()
	{
		return _sourcesModel2;
	}

	public Task<ManufacturerModel> GetTask()
	{
		return _task;
	}

	public Task<IdModelManager> GetTask2()
	{
		return _task2;
	}

	public Task<IReadOnlyList<SourceModel2>> GetTask3()
	{
		return _task3;
	}

	public Task<GuidManager4> GetTask4()
	{
		return _task4;
	}

	public Task<DisplayVersionModel> GetTask5()
	{
		return _task5;
	}

	public Task<ErrorModel2> GetTask6()
	{
		return _task6;
	}
}
