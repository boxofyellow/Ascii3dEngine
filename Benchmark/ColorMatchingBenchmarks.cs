using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

    /*
    From the last run
| Method        | N     | Mean        | Error     | StdDev    |
|-------------- |------ |------------:|----------:|----------:|
| FindAllColors | 0     |   142.90 ms |  1.764 ms |  1.650 ms |
| FindAllColors | 1     |   795.74 ms |  7.344 ms |  6.870 ms |
| FindAllColors | 2     |   565.98 ms |  9.647 ms |  9.024 ms |
| FindAllColors | 4     |   341.52 ms |  6.360 ms |  7.324 ms |
| FindAllColors | 8     |   198.88 ms |  3.123 ms |  2.921 ms |
| FindAllColors | 16    |   115.25 ms |  1.826 ms |  1.708 ms |
| FindAllColors | 32    |    77.17 ms |  0.565 ms |  0.472 ms |
| FindAllColors | 64    |    61.72 ms |  0.808 ms |  0.756 ms |
| FindAllColors | 128   |    54.76 ms |  0.454 ms |  0.424 ms |
| FindAllColors | 256   |    55.08 ms |  0.639 ms |  0.597 ms |
| FindAllColors | 512   |    64.92 ms |  0.813 ms |  0.760 ms |
| FindAllColors | 1024  |    86.76 ms |  0.995 ms |  0.882 ms |
| FindAllColors | 2048  |   217.00 ms |  4.187 ms |  3.916 ms |
| FindAllColors | 4096  |   274.59 ms |  5.052 ms |  4.725 ms |
| FindAllColors | 8192  |   273.32 ms |  4.359 ms |  3.864 ms |
| FindAllColors | 16384 | 2,153.77 ms | 12.355 ms | 10.317 ms |
    */

//[Config(typeof(TestFlagConfig))]
[SimpleJob(RuntimeMoniker.Net10_0)]
[MarkdownExporter, AsciiDocExporter, HtmlExporter, CsvExporter, RPlotExporter]
public class ColorMatchingBenchmarks
{
    //[Params(0)]
    [Params(0, 1, 2, 4, 8, 16, 32, 64, 128, 256, 512, 1024, 2048, 4096, 8192, 16384)]
    public int N;

    [GlobalSetup]
    public void Setup()
    {
        // This is really here to make sure we get this static info loaded before running our test
        if (StaticColorValidationData.TestColors.Length == 0)
        {
            Console.WriteLine("This should never show up");
        }

        // N == 0 will indicate that we should used the Crazy Match
        if (N > 0)
        {
            m_octree = StaticColorValidationData.CreateOctree(N);
        }
    }

    [Benchmark]
    public void FindAllColors()
    {
        for (int i = 0; i < StaticColorValidationData.TestColors.Length; i++)
        {
            if (N == 0)
            {
                ColorUtilities.BestMatch(StaticColorValidationData.Map, StaticColorValidationData.TestColors[i]);
            }
            else
            {
                m_octree!.BestMatch(StaticColorValidationData.TestColors[i]);
            }
        }
    }

    private ColorOctree? m_octree;
}