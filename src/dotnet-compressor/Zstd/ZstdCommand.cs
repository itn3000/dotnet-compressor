using System;
using System.Threading;
using System.Threading.Tasks;
using ConsoleAppFramework;
using ZstdSharp;

namespace dotnet_compressor.Zstd;

public class ZstdCommand
{
    /// <summary>
    /// zstandard compression command
    /// </summary>
    /// <param name="input">-i, input file path(default: standard input)</param>
    /// <param name="output">-o, output file path(default: standard output)</param>
    /// <param name="level">-l, compression level(from 0 to 9, higher is more reducible)</param>
    /// <param name="bufferSize">buffer size</param>
    /// <param name="token"></param>
    /// <returns>0 if success, other if error</returns>
    [Command("zstd compress|zstd c")]
    public async Task<int> Compress(string? input = null, string? output = null, int level = 3, int bufferSize = 0, CancellationToken token = default)
    {
        using var istm = Util.OpenInputStream(input);
        using var ostm = Util.OpenOutputStream(output, true);
        var compressor = new ZstdSharp.Compressor();
        using var ozstm = new CompressionStream(ostm, level, bufferSize);
        await istm.CopyToAsync(ozstm, token);
        return 0;
    }
    /// <summary>
    /// zstandard decompression command
    /// </summary>
    /// <param name="input">-i, input file path(default: standard input)</param>
    /// <param name="output">-o, output file path(default: standard output)</param>
    /// <param name="bufferSize">buffer size</param>
    /// <param name="token"></param>
    /// <returns>0 if success, other if error</returns>
    [Command("zstd decompress|zstd d")]
    public async Task<int> Decompress(string? input = null, string? output = null, int bufferSize = 0, CancellationToken token = default)
    {
        using var istm = Util.OpenInputStream(input);
        Console.Error.WriteLine($"canread={istm.CanRead}");
        using var ostm = Util.OpenOutputStream(output, true);
        using var izstm = new DecompressionStream(istm, bufferSize);
        await izstm.CopyToAsync(ostm, token);
        return 0;
    }

}