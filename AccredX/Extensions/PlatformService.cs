using DevExpress.Maui.Core;
using AccredX.Domain.Services;

namespace AccredX.Extensions;

public class PlatformService : IPlatformService {

    public TValue GetPlatformValue<TValue>(TValue android, TValue ios) {
        return ON.Platform(android, ios);
    }
}