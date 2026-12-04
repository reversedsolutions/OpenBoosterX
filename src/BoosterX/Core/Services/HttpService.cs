using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public sealed class HttpService : HttpClient
{
	private readonly CoreController23 _coreController23 = new CoreController23();

	private readonly object _syncRoot = new object();

	public HttpService()
		: base(new HttpClientHandler
		{
			MaxConnectionsPerServer = 6,
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		})
	{
		base.Timeout = TimeSpan.FromSeconds(60.0);
		_coreController23.RunAction();
		base.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "StoreLib");
	}

	public override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage httpRequestMessage, CancellationToken cancellationToken)
	{
		lock (_syncRoot)
		{
			httpRequestMessage.Headers.TryAddWithoutValidation("MS-CV", _coreController23.GetText2());
			_coreController23.GetText3();
		}
		return await SendHttpRequestAsync(httpRequestMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	[DebuggerHidden]
	private Task<HttpResponseMessage> SendHttpRequestAsync(HttpRequestMessage httpRequestMessage, CancellationToken cancellationToken)
	{
		return base.SendAsync(httpRequestMessage, cancellationToken);
	}
}
