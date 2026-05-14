using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GerenciadorDePartidas.Api.Extensions;

internal static class ModelStateExtension
{
    public static void ConfigureModelState(this ModelStateDictionary modelState,
        IReadOnlyDictionary<string, string[]> notifications)
    {
        foreach (var notification in notifications)
        {
            string key = notification.Key;
            string[] values = notification.Value;

            foreach (var value in values)
            {
                modelState.AddModelError(key, value);
            }
        }
    }
}