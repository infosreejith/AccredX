
namespace AccredX.Domain.Services;

public interface IPlatformService {
    TValue GetPlatformValue<TValue>(TValue android, TValue ios);
}