//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;

namespace Cliver
{
    /// <summary>
    /// Writing to Head session
    /// </summary>
    public static partial class Log
    {
        /// <summary>
        /// Write exception with details to Default log of Head session.
        /// </summary>
        /// <param name="e"></param>
        public static void Error(Exception e)
        {
            Head.Error(e);
        }

        /// <summary>
        /// Write exception without details to Default log of Head session.
        /// </summary>
        /// <param name="e"></param>
        public static void Error2(Exception e)
        {
            Head.Error2(e);
        }

        /// <summary>
        /// Write error with trace details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        public static void Error(string message)
        {
            Head.Error(message);
        }

        /// <summary>
        /// Write error with exception and details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="e"></param>
        public static void Error(string message, Exception e)
        {
            Head.Error(message, e);
        }

        /// <summary>
        /// Write error without trace details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        static public void Error2(string message)
        {
            Head.Error2(message);
        }

        /// <summary>
        /// Write error with exception and without trace details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="e"></param>
        static public void Error2(string message, Exception e)
        {
            Head.Error2(message, e);
        }

        /// <summary>
        /// Write object with the stack information to Default log of Head session.
        /// </summary>
        /// <param name="object_"></param>
        static public void Trace(object object_ = null)
        {
            Head.Trace(object_);
        }

        /// <summary>
        /// Write error with details and terminate the process to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        static public void Exit(string message)
        {
            Head.Exit(message);
        }

        /// <summary>
        /// Write error without details and terminate the process to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        static public void Exit2(string message)
        {
            Head.Exit2(message);
        }

        /// <summary>
        /// Write exception with details and terminate the process to Default log of Head session.
        /// </summary>
        /// <param name="e"></param>
        static public void Exit(Exception e)
        {
            Head.Exit(e);
        }

        /// <summary>
        /// Write warning with stack details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        static public void Warning(string message)
        {
            Head.Warning(message);
        }

        /// <summary>
        /// Write warning with exception and details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="e"></param>
        static public void Warning(string message, Exception e)
        {
            Head.Warning(message, e);
        }

        /// <summary>
        /// Write warning without details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        static public void Warning2(string message)
        {
            Head.Warning2(message);
        }

        /// <summary>
        /// Write warning with exception and without details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="e"></param>
        static public void Warning2(string message, Exception e)
        {
            Head.Warning2(message, e);
        }

        /// <summary>
        /// Write exception with details to Default log of Head session.
        /// </summary>
        /// <param name="e"></param>
        static public void Warning(Exception e)
        {
            Head.Warning(e);
        }

        /// <summary>
        /// Write exception without details to Default log of Head session.
        /// </summary>
        /// <param name="e"></param>
        static public void Warning2(Exception e)
        {
            Head.Warning2(e);
        }

        /// <summary>
        /// Write message with details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        static public void Inform0(string message)
        {
            Head.Inform0(message);
        }

        /// <summary>
        /// Write message without details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        static public void Inform(string message)
        {
            Head.Inform(message);
        }

        /// <summary>
        /// Write debug message with details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        static public void Debug0(string message)
        {
            Head.Debug0(message);
        }

        /// <summary>
        /// Write debug message without details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        static public void Debug(string message)
        {
            Head.Debug(message);
        }

        /// <summary>
        /// Write with details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        static public void Write0(string message)
        {
            Head.Write0(message);
        }

        /// <summary>
        /// Write without details to Default log of Head session.
        /// </summary>
        /// <param name="message"></param>
        static public void Write(string message)
        {
            Head.Write(message);
        }

        /// <summary>
        /// Write to Default log of Head session.
        /// </summary>
        /// <param name="messageType"></param>
        /// <param name="message"></param>
        /// <param name="details"></param>
        static public void Write(MessageType messageType, string message, string details = null)
        {
            Head.Write(messageType, message, details);
        }

        /// <summary>
        /// Write to Default log of Head session.
        /// MessageException types are processed respectively.
        /// </summary>
        /// <param name="e"></param>
        static public void Write(Exception e)
        {
            Head.Write(e);
        }

        /// <summary>
        /// Write to Default log of Head session.
        /// MessageException types are processed respectively.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="e"></param>
        //static public void Write(string message, Exception e)
        //{
        //    Head.Write(message, e);
        //}       
    }
}