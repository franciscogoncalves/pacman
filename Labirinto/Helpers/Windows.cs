#region Using directives
using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.Globalization;
#endregion

namespace Labirinto.Helpers
{
    class Windows
    {
        //#region NativeMethods helper class (required for FxCop checks)
        //internal class NativeMethods
        //{
        //    /// <summary>
        //    /// Don't allow instantiating this class.
        //    /// </summary>
        //    private NativeMethods()
        //    {
        //    } // NativeMethods()

        //    /// <summary>
        //    /// Query performance (high resolution) timer frequency
        //    /// </summary>
        //    /// <param name="lpFrequency">current frequency</param>
        //    [System.Security.SuppressUnmanagedCodeSecurity]
        //    [DllImport("Kernel32.dll")]
        //    [return: MarshalAs(UnmanagedType.Bool)]
        //    internal static extern bool QueryPerformanceFrequency(
        //        out long lpFrequency);

        //    /// <summary>
        //    /// Query performance (high resolution) timer counter
        //    /// </summary>
        //    /// <param name="lpCounter">current counter value</param>
        //    [System.Security.SuppressUnmanagedCodeSecurity]
        //    [DllImport("Kernel32.dll")]
        //    [return: MarshalAs(UnmanagedType.Bool)]
        //    internal static extern bool QueryPerformanceCounter(
        //        out long lpCounter);
        //} // class NativeMethods
        //#endregion

        //#region Constructor
        ///// <summary>
        ///// Don't allow instantiating this class.
        ///// </summary>
        //private Windows()
        //{
        //} // WindowsHelper()
        //#endregion

        //#region Performance counters and getting ns time
        ///// <summary>
        ///// Get current performance timer counter value
        ///// (using QueryPerformanceCounter)
        ///// </summary>
        //public static long GetPerformanceCounter()
        //{
        //    long l;
        //    NativeMethods.QueryPerformanceCounter(out l);
        //    return l;
        //} // GetPerformanceCounter()

        ///// <summary>
        ///// Get current performance timer frequency
        ///// (using QueryPerformanceFrequency)
        ///// </summary>
        //public static long GetPerformanceFrequency()
        //{
        //    long l;
        //    NativeMethods.QueryPerformanceFrequency(out l);
        //    return l;
        //} // GetPerformanceFrequency()

        //public static long performanceFrequency = GetPerformanceFrequency();

        ///// <summary>
        ///// Convert performance counter value to ns.
        ///// </summary>
        ///// <param name="perfCounter">Counter difference from 2 values</param>
        //static public long ConvertToNs(long perfCounter)
        //{
        //    return perfCounter * 1000000 / performanceFrequency;
        //} // ConvertToNs(perfCounter)

        ///// <summary>
        ///// For frame per seconds calculations: Start tick in ns
        ///// (when start counting frames)
        ///// </summary>
        //private static long startTimeNs =
        //    ConvertToNs(Windows.GetPerformanceCounter());

        ///// <summary>
        ///// Get total elapsed time in ms
        ///// </summary>
        //public static int MsTotal
        //{
        //    get
        //    {
        //        return (int)((ConvertToNs(Windows.GetPerformanceCounter()) -
        //            startTimeNs) / 1000);
        //    } // get
        //} // MsTotal
        
       // #endregion
    }
}
