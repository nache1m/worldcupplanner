using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Forms;

namespace InterfazUsuario;

public static class ImageHelper
{
    public static async Task<string?> ToBase64DataUriAsync(IBrowserFile? file)
    {
        if (file is null)
            return null;

        using var stream = file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        var bytes = ms.ToArray();
        var base64 = Convert.ToBase64String(bytes);
        return $"data:{file.ContentType};base64,{base64}";
    }
}