using AuditNow.Core.Configuration;
using AuditNow.Core.Infrastructure;
using AuditNow.Services.Plugins;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web.Framework.Security;

/// <summary>
/// File useFilePermission helper
/// </summary>
public static partial class FilePermissionHelper
{
    #region Utilities
    private static bool CheckUserFilePermissions(int useFilePermission, bool checkRead, bool checkWrite, bool checkModify, bool checkDelete)
    {
        // Read permissions
        var tReadPermission = new[] { 5, 6, 7 };
        // Write permissions
        var tWritePermission = new[] { 2, 3, 6, 7 };

        // Check if user has read permission
        if(checkRead && tReadPermission.Contains(useFilePermission))
            return true;

        return (checkWrite || checkModify || checkDelete) && tWritePermission.Contains(useFilePermission);
    }
    /// <summary>
    /// Check if the user has the required permissions
    /// </summary>
    /// <param name="fileSytemAccessRule"></param>
    /// <param name="deleteIsDeny"></param>
    /// <param name="modifyIsDeny"></param>
    /// <param name="readIsDeny"></param>
    /// <param name="writeIsDeny"></param>
    /// <param name="deleteIsAllow"></param>
    /// <param name="modifyIsAllow"></param>
    /// <param name="readIsAllow"></param>
    /// <param name="writeIsAllow"></param>
    [SupportedOSPlatform("windows")]
    private static void CheckAccessRules(FileSystemAccessRule fileSytemAccessRule,
        ref bool deleteIsDeny,
        ref bool modifyIsDeny, 
        ref bool readIsDeny, 
        ref bool writeIsDeny,
        ref bool deleteIsAllow,
        ref bool modifyIsAllow,
        ref bool readIsAllow,
        ref bool writeIsAllow)
    {
        switch(fileSytemAccessRule.AccessControlType)
        {
            case AccessControlType.Deny:
                if(CheckAccessRuleLocal(fileSytemAccessRule, FileSystemRights.Delete))
                    deleteIsDeny = true;
                if(CheckAccessRuleLocal(fileSytemAccessRule, FileSystemRights.Modify))
                    modifyIsDeny = true;
                if(CheckAccessRuleLocal(fileSytemAccessRule, FileSystemRights.Read))
                    readIsDeny = true;
                if(CheckAccessRuleLocal(fileSytemAccessRule, FileSystemRights.Write))
                    writeIsDeny = true;

                return;

            case AccessControlType.Allow:
                if(CheckAccessRuleLocal(fileSytemAccessRule, FileSystemRights.Delete))
                    deleteIsAllow = true;
                if(CheckAccessRuleLocal(fileSytemAccessRule, FileSystemRights.Modify))
                    modifyIsAllow = true;
                if(CheckAccessRuleLocal(fileSytemAccessRule, FileSystemRights.Read))
                    readIsAllow = true;
                if(CheckAccessRuleLocal(fileSytemAccessRule, FileSystemRights.Write))
                    writeIsAllow = true;

                return; 
        }
    }
    /// <summary>
    /// Check if the file system rights are contained in the file system access rule
    /// </summary>
    /// <param name="fileSytemAccessRule"></param>
    /// <param name="fileSystemRights"></param>
    /// <returns></returns>
    [SupportedOSPlatform("windows")]
    private static bool CheckAccessRuleLocal(FileSystemAccessRule fileSytemAccessRule, FileSystemRights fileSystemRights)
    {
        // Check if the file system rights are contained in the file system access rule
        return (fileSystemRights & fileSytemAccessRule.FileSystemRights) == fileSystemRights;
    }

    [SupportedOSPlatform("windows")]
    public static bool CheckPermissionsInWindows(IAxiosFileProvider fileProvider, string path, bool checkRead, bool checkWrite, bool checkModify, bool checkDelete)
    {
        var tPermissionAreGranted = true;

        try
        {
            var tCurrentIdentity = WindowsIdentity.GetCurrent();

            var tReadIsDeny = false;
            var tWriteIsDeny = false;
            var tModifyIsDeny = false;
            var tDeleteIsDeny = false;

            var tReadIsAllow = false;
            var tWriteIsAllow = false;
            var tModifyIsAllow = false;
            var tDeleteIsAllow = false;

            var tFileSystemRules = fileProvider.GetAccessControl(path).GetAccessRules(true, true, typeof(SecurityIdentifier))
                .Cast<FileSystemAccessRule>()
                .ToList();

            foreach(var tFileSystemRule in tFileSystemRules.Where(tRule => tCurrentIdentity.User?.Equals(tRule.IdentityReference) ?? false))
                CheckAccessRules(tFileSystemRule, ref tDeleteIsDeny, ref tModifyIsDeny, ref tReadIsDeny, ref tWriteIsDeny, ref tDeleteIsAllow, ref tModifyIsAllow, ref tReadIsAllow, ref tWriteIsAllow);

            if(tCurrentIdentity.Groups != null)
            {
                foreach(var tGroup in tCurrentIdentity.Groups)
                    foreach(var tFileSystemRule in tFileSystemRules.Where(tRule => tGroup.Equals(tRule.IdentityReference)))
                        CheckAccessRules(tFileSystemRule, ref tDeleteIsDeny, ref tModifyIsDeny, ref tReadIsDeny, ref tWriteIsDeny, ref tDeleteIsAllow, ref tModifyIsAllow, ref tReadIsAllow, ref tWriteIsAllow);
            }

            tDeleteIsAllow = !tDeleteIsDeny && tDeleteIsAllow;
            tModifyIsAllow = !tModifyIsDeny && tModifyIsAllow;
            tReadIsAllow = !tReadIsDeny && tReadIsAllow;
            tWriteIsAllow = !tWriteIsDeny && tWriteIsAllow;

            if(checkRead)
                tPermissionAreGranted = tReadIsAllow;

            if(checkWrite)
                tPermissionAreGranted = tPermissionAreGranted && tWriteIsAllow;

            if(checkModify)
                tPermissionAreGranted = tPermissionAreGranted && tModifyIsAllow;

            if(checkDelete)
                tPermissionAreGranted = tPermissionAreGranted && tDeleteIsAllow;

        }
        catch(IOException)
        {
            return false;
        }
        catch
        {
            return true;
        }

        return tPermissionAreGranted;
    }
    /// <summary>
    /// Check permissions (Windows)
    /// </summary>
    /// <param name="filePermissionCheck">Struct with parameter values</param>
    /// <returns>Result</returns>
    [SupportedOSPlatform("windows")]
    public static bool CheckPermissionsInWindows(FilePermissionCheck filePermissionCheck)
    {
        var tPermissionAreGranted = true;

        try
        {
            var tCurrentIdentity = WindowsIdentity.GetCurrent();

            var tReadIsDeny = false;
            var tWriteIsDeny = false;
            var tModifyIsDeny = false;
            var tDeleteIsDeny = false;

            var tReadIsAllow = false;
            var tWriteIsAllow = false;
            var tModifyIsAllow = false;
            var tDeleteIsAllow = false;

            var tFileSystemRules = filePermissionCheck.FileProvider.GetAccessControl(filePermissionCheck.Path).GetAccessRules(true, true, typeof(SecurityIdentifier))
                .Cast<FileSystemAccessRule>()
                .ToList();

            foreach(var tFileSystemRule in tFileSystemRules.Where(tRule => tCurrentIdentity.User?.Equals(tRule.IdentityReference) ?? false))
                CheckAccessRules(tFileSystemRule, ref tDeleteIsDeny, ref tModifyIsDeny, ref tReadIsDeny, ref tWriteIsDeny, ref tDeleteIsAllow, ref tModifyIsAllow, ref tReadIsAllow, ref tWriteIsAllow);

            if(tCurrentIdentity.Groups != null)
            {
                foreach(var tGroup in tCurrentIdentity.Groups)
                    foreach(var tFileSystemRule in tFileSystemRules.Where(tRule => tGroup.Equals(tRule.IdentityReference)))
                        CheckAccessRules(tFileSystemRule, ref tDeleteIsDeny, ref tModifyIsDeny, ref tReadIsDeny, ref tWriteIsDeny, ref tDeleteIsAllow, ref tModifyIsAllow, ref tReadIsAllow, ref tWriteIsAllow);
            }

            tDeleteIsAllow = !tDeleteIsDeny && tDeleteIsAllow;
            tModifyIsAllow = !tModifyIsDeny && tModifyIsAllow;
            tReadIsAllow = !tReadIsDeny && tReadIsAllow;
            tWriteIsAllow = !tWriteIsDeny && tWriteIsAllow;

            if(filePermissionCheck.CheckRead)
                tPermissionAreGranted = tReadIsAllow;

            if(filePermissionCheck.CheckWrite)
                tPermissionAreGranted = tPermissionAreGranted && tWriteIsAllow;

            if(filePermissionCheck.CheckModify)
                tPermissionAreGranted = tPermissionAreGranted && tModifyIsAllow;

            if(filePermissionCheck.CheckDelete)
                tPermissionAreGranted = tPermissionAreGranted && tDeleteIsAllow;

        }
        catch(IOException)
        {
            return false;
        }
        catch
        {
            return true;
        }

        return tPermissionAreGranted;
    }

    /// <summary>
    /// Check permissions
    /// </summary>
    /// <param name="path">Path</param>
    /// <param name="checkRead">Check read</param>
    /// <param name="checkWrite">Check write</param>
    /// <param name="checkModify">Check modify</param>
    /// <param name="checkDelete">Check delete</param>
    /// <returns>Result</returns>
    private static bool CheckPermissionsInUnix(string path, bool checkRead, bool checkWrite, bool checkModify, bool checkDelete)
    {
        //MacOSX file permission check differs slightly from linux
        var arguments = RuntimeInformation.IsOSPlatform(OSPlatform.OSX)
            ? $"-c \"stat -f '%A %u %g' '{path}'\""
            : $"-c \"stat -c '%a %u %g' '{path}'\"";

        try
        {
            //create bash command like
            //sh -c "stat -c '%a %u %g' <file>"
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    FileName = "sh",
                    Arguments = arguments
                }
            };
            process.Start();
            process.WaitForExit();

            //result look like: 555 1111 2222
            //where 555 - file permissions, 1111 - file owner ID, 2222 - file group ID
            var result = process.StandardOutput.ReadToEnd().Trim('\n').Split(' ');

            var filePermissions = result[0].Select(p => (int)char.GetNumericValue(p)).ToList();
            var isOwner = CurrentOSUser.UserId == result[1];
            var isInGroup = CurrentOSUser.Groups?.Contains(result[2]);

            var filePermission =
                isOwner ? filePermissions[0] : (isInGroup.HasValue ? filePermissions[1] : filePermissions[2]);

            return CheckUserFilePermissions(filePermission, checkRead, checkWrite, checkModify, checkDelete);
        }
        catch
        {
            return false;
        }
    }
    /// <summary>
    /// Check permissions (Unix)
    /// </summary>
    /// <param name="filePermissionCheck">Struct with parameter values</param>
    /// <returns>Result</returns>
    private static bool CheckPermissionsInUnix(FilePermissionCheck filePermissionCheck)
    {
        //MacOSX file permission check differs slightly from linux
        var arguments = RuntimeInformation.IsOSPlatform(OSPlatform.OSX)
            ? $"-c \"stat -f '%A %u %g' '{filePermissionCheck.Path}'\""
            : $"-c \"stat -c '%a %u %g' '{filePermissionCheck.Path}'\"";

        try
        {
            //create bash command like
            //sh -c "stat -c '%a %u %g' <file>"
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    FileName = "sh",
                    Arguments = arguments
                }
            };
            process.Start();
            process.WaitForExit();

            //result look like: 555 1111 2222
            //where 555 - file permissions, 1111 - file owner ID, 2222 - file group ID
            var result = process.StandardOutput.ReadToEnd().Trim('\n').Split(' ');

            var filePermissions = result[0].Select(p => (int)char.GetNumericValue(p)).ToList();
            var isOwner = CurrentOSUser.UserId == result[1];
            var isInGroup = CurrentOSUser.Groups?.Contains(result[2]);

            var filePermission =
                isOwner ? filePermissions[0] : (isInGroup.HasValue ? filePermissions[1] : filePermissions[2]);

            return CheckUserFilePermissions(filePermission, filePermissionCheck.CheckRead, filePermissionCheck.CheckWrite, filePermissionCheck.CheckModify, filePermissionCheck.CheckDelete);
        }
        catch
        {
            return false;
        }
    }

    #endregion

    #region Methods
    public static bool CheckPermissions(this IAxiosFileProvider fileProvider, string path, bool checkRead, bool checkWrite, bool checkModify, bool checkDelete)
    {
        if(!(fileProvider.FileExists(path) || fileProvider.DirectoryExists(path)))
            return true;

        var tResult = false;
        
        switch(Environment.OSVersion.Platform)
        {
            case PlatformID.Win32NT:
                if(OperatingSystem.IsWindows())
                    tResult = CheckPermissionsInWindows(fileProvider, path, checkRead, checkWrite, checkModify, checkDelete);
                break;
            case PlatformID.Unix:
                tResult = CheckPermissionsInUnix(path, checkRead, checkWrite, checkModify, checkDelete);
                break;
        }
        
        return tResult;
    }

    public static bool CheckPermissions(this FilePermissionCheck filePermissionCheck)
    {
        if(!(filePermissionCheck.FileProvider.FileExists(filePermissionCheck.Path) || filePermissionCheck.FileProvider.DirectoryExists(filePermissionCheck.Path)))
            return true;

        var tResult = false;

        switch(Environment.OSVersion.Platform)
        {
            case PlatformID.Win32NT:
                if(OperatingSystem.IsWindows())
                    tResult = CheckPermissionsInWindows(filePermissionCheck);
                break;
            case PlatformID.Unix:
                tResult = CheckPermissionsInUnix(filePermissionCheck);
                break;
        }

        return tResult;
    }
    /// <summary>
    /// Gets a list of directories (physical paths) which require write permission
    /// </summary>
    /// <returns>Result</returns>
    public static IEnumerable<string> GetDirectoriesWrite(this IAxiosFileProvider fileProvider)
    {
        // Start from the root directory to check for write permissions
        var tRootDirectory = fileProvider.MapPath("~/");

        // Directories to check for write permissions
        var tDirectoriesToCheck = new List<string>
        {
            fileProvider.Combine(tRootDirectory, "App_Data"),
            fileProvider.Combine(tRootDirectory, "bin"),
            fileProvider.Combine(tRootDirectory, "logs"),
            fileProvider.Combine(tRootDirectory, "Plugins"),
            fileProvider.Combine(tRootDirectory, @"Plugins\Uploaded"),
            fileProvider.Combine(tRootDirectory, @"wwwroot\.well-known"),
            fileProvider.Combine(tRootDirectory, @"wwwroot\bundles"),
            fileProvider.Combine(tRootDirectory, @"wwwroot\db_backups"),
            fileProvider.Combine(tRootDirectory, @"wwwroot\files"),
            fileProvider.Combine(tRootDirectory, @"wwwroot\files\exportimport"),
            fileProvider.Combine(tRootDirectory, @"wwwroot\icons"),
            fileProvider.Combine(tRootDirectory, @"wwwroot\images"),
            fileProvider.Combine(tRootDirectory, @"wwwroot\images\thumbs"),
            fileProvider.Combine(tRootDirectory, @"wwwroot\images\uploaded"),
            fileProvider.Combine(tRootDirectory, @"wwwroot\sitemaps")
        };

        return tDirectoriesToCheck;
    }
    /// <summary>
    /// Gets a list of files (physical paths) which require write permission
    /// </summary>
    /// <returns>Result</returns>
    public static IEnumerable<string> GetFilesWrite(this IAxiosFileProvider fileProvider)
    {
        return new List<string>
        {
            fileProvider.MapPath(AuditNowPluginDefaults.PluginsInfoFilePath),
            fileProvider.MapPath(AuditNowConfigurationDefaults.AppSettingsFilePath)
        };
    }
    #endregion
}
