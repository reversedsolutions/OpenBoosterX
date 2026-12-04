using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace BoosterX.Core;

public sealed class UdpClientManager
{
	private UdpClient _udpClient;

	private IPEndPoint _pEndPoint;

	private CancellationTokenSource _cts;

	private Thread _thread;

	private Thread _thread2;

	private Thread _thread3;

	private ConcurrentDictionary<int, long> _cache;

	private List<PingModel> _list;

	private readonly object _syncRoot = new object();

	private int _count;

	private int _count2;

	private int _count3;

	private int _count4 = 2000;

	private int _count5;

	private bool _isEnabled;

	private int _count6 = 1;

	private int _count7 = 1;

	private int _count8 = 1300;

	private EventHandler<PingModel> _eventHandler;

	public UdpClientManager()
	{
		_cache = new ConcurrentDictionary<int, long>();
		_list = new List<PingModel>();
		_count5 = 0;
	}

	public void RunAction(int value)
	{
		_count8 = DoubleHelper.CalculateValue(value, 200, 1400);
	}

	public void Subscribe(EventHandler<PingModel> eventHandler)
	{
		EventHandler<PingModel> eventHandler2 = _eventHandler;
		EventHandler<PingModel> eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler<PingModel> value = (EventHandler<PingModel>)Delegate.Combine(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public void Unsubscribe(EventHandler<PingModel> eventHandler)
	{
		EventHandler<PingModel> eventHandler2 = _eventHandler;
		EventHandler<PingModel> eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler<PingModel> value = (EventHandler<PingModel>)Delegate.Remove(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public void RunActionString(string value, int count, int count2, int count3, int count4)
	{
		_isEnabled = false;
		_count7 = 0;
		_count6 = 0;
		_count = Math.Max(1, count3);
		_count3 = DoubleHelper.CalculateValue(count4, 1, 65503);
		_count2 = count2 * _count;
		RunAction3(value, count);
	}

	public void RunAction2(string value, int count, int count2, int count3, int count4, int count5)
	{
		_isEnabled = true;
		_count = Math.Max(1, count3);
		int num = Math.Max(1, count4);
		int num2 = Math.Max(1, count5);
		if (num2 < num)
		{
			num2 = num;
		}
		_count6 = DoubleHelper.CalculateValue(num, 1, 65503);
		_count7 = DoubleHelper.CalculateValue(num2, 1, 65503);
		_count2 = count2 * _count;
		RunAction3(value, count);
	}

	private void RunAction3(string value, int count)
	{
		_cts = new CancellationTokenSource();
		_pEndPoint = new IPEndPoint(Dns.GetHostAddresses(value).First(), count);
		_udpClient = new UdpClient();
		_udpClient.Connect(_pEndPoint);
		_udpClient.Client.ReceiveTimeout = _count4;
		_thread = new Thread(AddEntry)
		{
			IsBackground = true,
			Priority = ThreadPriority.Highest
		};
		_thread2 = new Thread(AddEntry2)
		{
			IsBackground = true,
			Priority = ThreadPriority.Highest
		};
		_thread3 = new Thread(AddEntry3)
		{
			IsBackground = true,
			Priority = ThreadPriority.Highest
		};
		_thread.Start();
		_thread2.Start();
		_thread3.Start();
	}

	public void CancelOperation()
	{
		_cts?.Cancel();
		_udpClient?.Close();
		_thread?.Join();
		_thread2?.Join();
		_thread3?.Join();
	}

	public List<PingModel> GetPingModel()
	{
		lock (_syncRoot)
		{
			return new List<PingModel>(_list);
		}
	}

	public List<PingModel> GetPingModel2()
	{
		List<PingModel> pingModel = GetPingModel();
		lock (_syncRoot)
		{
			_list.Clear();
			_cache.Clear();
			return pingModel;
		}
	}

	private void AddEntry()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		long num = Math.Max(1L, Stopwatch.Frequency / Math.Max(1, _count));
		long num2 = stopwatch.ElapsedTicks;
		int num3 = 0;
		Random random = new Random();
		while (!_cts.IsCancellationRequested && num3 < _count2)
		{
			while (stopwatch.ElapsedTicks < num2)
			{
				Thread.SpinWait(10);
				if (_cts.IsCancellationRequested)
				{
					return;
				}
			}
			int num4 = Interlocked.Increment(ref _count5);
			long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			_cache[num4] = elapsedMilliseconds;
			int num5 = (_isEnabled ? random.Next(_count6, _count7 + 1) : _count3);
			byte[] array = new byte[num5];
			random.NextBytes(array);
			int val = Math.Max(1, _count8);
			int num6 = num5;
			int num7 = 0;
			bool flag = true;
			while (num6 > 0)
			{
				int num8 = Math.Min(val, num6);
				byte[] array2 = new byte[4 + num8];
				array2[0] = (byte)(num4 >> 24);
				array2[1] = (byte)(num4 >> 16);
				array2[2] = (byte)(num4 >> 8);
				array2[3] = (byte)num4;
				Buffer.BlockCopy(array, num7, array2, 4, num8);
				try
				{
					_udpClient.Send(array2, array2.Length);
				}
				catch (Exception)
				{
					if (flag)
					{
						PingModel pingModel = new PingModel
						{
							Success = false,
							SendTime = elapsedMilliseconds,
							ReceiveTime = stopwatch.ElapsedMilliseconds
						};
						lock (_syncRoot)
						{
							_list.Add(pingModel);
						}
						_eventHandler?.Invoke(this, pingModel);
						_cache.TryRemove(num4, out var _);
					}
					break;
				}
				num7 += num8;
				num6 -= num8;
				flag = false;
			}
			num3++;
			num2 += num;
		}
	}

	private void AddEntry2()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (!_cts.IsCancellationRequested)
		{
			try
			{
				IPEndPoint remoteEP = null;
				byte[] array = _udpClient.Receive(ref remoteEP);
				long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
				if (array.Length < 4)
				{
					continue;
				}
				int key = (array[0] << 24) | (array[1] << 16) | (array[2] << 8) | array[3];
				if (_cache.TryRemove(key, out var value))
				{
					long num = elapsedMilliseconds - value;
					PingModel pingModel = new PingModel
					{
						Success = true,
						Ping = num,
						SendTime = value,
						ReceiveTime = elapsedMilliseconds
					};
					lock (_syncRoot)
					{
						_list.Add(pingModel);
					}
					_eventHandler?.Invoke(this, pingModel);
				}
			}
			catch (SocketException ex)
			{
				if (_cts.IsCancellationRequested)
				{
					break;
				}
				_ = ex.SocketErrorCode;
			}
			catch (ObjectDisposedException)
			{
				break;
			}
			catch (Exception)
			{
			}
		}
	}

	private void AddEntry3()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (!_cts.IsCancellationRequested)
		{
			long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			KeyValuePair<int, long>[] array = _cache.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				KeyValuePair<int, long> keyValuePair = array[i];
				int key = keyValuePair.Key;
				long value = keyValuePair.Value;
				if (elapsedMilliseconds - value > _count4 && _cache.TryRemove(key, out var _))
				{
					PingModel pingModel = new PingModel
					{
						Success = false,
						SendTime = value,
						ReceiveTime = elapsedMilliseconds
					};
					lock (_syncRoot)
					{
						_list.Add(pingModel);
					}
					_eventHandler?.Invoke(this, pingModel);
				}
			}
			Thread.Sleep(10);
		}
	}
}
