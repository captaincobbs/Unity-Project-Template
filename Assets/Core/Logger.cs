using System;

using UnityEngine;

namespace Assets.Core
{
    /// <summary>Handles diagnostics, logging, and error reporting for all subsystems.</summary>
    public static class Logger
    {
        public static void Log(string message)
        {
            Debug.Log(message);
        }

        public static void LogWarning(string message)
        {
            Debug.LogWarning(message);
        }

        public static void LogError(string message)
        {
            Debug.LogError(message);
        }

        public static void LogException(string message, Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}
