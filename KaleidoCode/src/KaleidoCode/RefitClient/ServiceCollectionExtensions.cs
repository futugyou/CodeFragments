
namespace KaleidoCode.RefitClient;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRefitClientExtension(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddRefitGeneratedClient<IGitHubApi>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.github.com"))
            .AddResilienceHandler("GitHubResiliencePipeline", builder =>
            {
                // 1. 外层：重试策略（对应原本的 retryPolicy）
                // 每次尝试（包含超时的尝试）失败后，固定等待 5 秒，最多重试 10 次
                builder.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 10,
                    Delay = TimeSpan.FromMilliseconds(5000),
                    BackoffType = DelayBackoffType.Constant,
                    // 默认的 ShouldHandle 已自动包含：
                    // - HttpRequestException (网络错误)
                    // - 5xx 服务器错误 & 408 Request Timeout
                    // - TimeoutRejectedException (由下方内层超时策略抛出的异常)
                });

                // 2. 内层：单次请求超时策略（对应原本的 timeoutPolicy）
                // 限制每次 HTTP 请求最长等待 30 秒，超时后抛出 TimeoutRejectedException 触发外层重试
                builder.AddTimeout(new HttpTimeoutStrategyOptions
                {
                    Timeout = TimeSpan.FromMilliseconds(30000)
                });
            });

        return services;
    }
}
