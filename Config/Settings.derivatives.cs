//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************

using System;
using System.IO;

#pragma warning disable IDE1006 //suppress: naming rule violation prefix '__' is not expected

namespace Cliver
{
    /// <summary>
    /// Instances of this class are to be stored in CommonApplicationData folder.
    /// CliverWinRoutines lib contains AppSettings adapted for Windows.
    /// </summary>
    public class AppSettings : Settings
    {
        /*//version with static __StorageDir
        /// <summary>
        /// (!)A Settings derivative or some of its ancestors must define this public static getter to specify the storage directory.
        /// </summary>
        new public static string __StorageDir { get; private set; } = Log.AppCompanyCommonDataDir + Path.DirectorySeparatorChar + Config.CONFIG_FOLDER_NAME; 
        */

        /// <summary>
        /// Storage folder for this Settings located in CommonApplicationData.
        /// </summary>
        sealed public override string __StorageDir { get; protected set; } = StorageDir;

        /// <summary>
        /// Storage folder for this Settings located in CommonApplicationData.
        /// </summary>
        public static readonly string StorageDir = Log.AppCompanyCommonDataDir + Path.DirectorySeparatorChar + Config.CONFIG_FOLDER_NAME;
    }

    /// <summary>
    /// Instances of this class are to be stored in LocalApplicationData folder.
    /// </summary>
    public class UserSettings : Settings
    {
        /*//version with static __StorageDir
        /// <summary>
        /// (!)A Settings derivative or some of its ancestors must define this public static getter to specify the storage directory.
        /// </summary>
        new public static string __StorageDir { get; private set; } = Log.AppCompanyUserDataDir + Path.DirectorySeparatorChar + Config.CONFIG_FOLDER_NAME;
        */

        /// <summary>
        /// Storage folder for this Settings located in LocalApplicationData.
        /// </summary>
        sealed public override string __StorageDir { get; protected set; } = StorageDir;

        /// <summary>
        /// Storage folder for this Settings located in LocalApplicationData.
        /// </summary>
        public static readonly string StorageDir = Log.AppCompanyUserDataDir + Path.DirectorySeparatorChar + Config.CONFIG_FOLDER_NAME;
    }

    /// <summary>
    /// Instances of this class are to be stored in the app's folder/config folder.
    /// </summary>
    public class PortableSettings : Settings
    {
        /// <summary>
        /// Storage folder for this Settings located in the app's folder/config folder.
        /// </summary>
        sealed public override string __StorageDir { get; protected set; } = StorageDir;

        /// <summary>
        /// Storage folder for this Settings located in the app's folder/config folder.
        /// </summary>
        public static readonly string StorageDir = Log.AppDir + Path.DirectorySeparatorChar + Config.CONFIG_FOLDER_NAME;
    }

    /// <summary>
    /// Instances of this class are to be stored directly in the app's folder.
    /// That's the storage settings file coincides with the initial settings file which thus be ovewritten by Save() call.
    /// </summary>
    public class PortableSettings0 : Settings
    {
        /// <summary>
        /// Storage folder for this Settings located in the app's folder.
        /// </summary>
        sealed public override string __StorageDir { get; protected set; } = StorageDir;

        /// <summary>
        /// Storage folder for this Settings located in the app's folder.
        /// </summary>
        public static readonly string StorageDir = Log.AppDir;
    }
}