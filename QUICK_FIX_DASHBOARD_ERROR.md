# Quick Fix: Dashboard Load Error

## Problem
Dashboard crashes with "An error occurred while executing the command definition"

## Root Cause
Added `AnhDaiDien` property to `NguoiDung` model but **migration not run yet**.
Database doesn't have the column, so Entity Framework fails when loading user data.

## Solution 1: Run Migration (RECOMMENDED)

**In Visual Studio Package Manager Console:**

```powershell
Add-Migration AddAnhDaiDienToNguoiDung
Update-Database
```

Then restart the application.

## Solution 2: Temporary Disable Avatar Feature

If you can't run migration right now, temporarily comment out the avatar loading:

**File:** `frmMain.cs`, method `UpdateUserDisplay()`

Comment out lines 42-69:
```csharp
// TEMPORARILY DISABLED - Run migration first
/*
try
{
    if (!string.IsNullOrEmpty(currentUser.AnhDaiDien) && System.IO.File.Exists(currentUser.AnhDaiDien))
    {
        // ... avatar loading code
    }
}
catch { ... }
*/
LoadDefaultUserAvatar(); // Just use default for now
```

## Already Applied Safety Fix

I've already added outer try-catch in `UpdateUserDisplay()` but Entity Framework throws error **before** that code runs, during `Session.CurrentUser` property access.

## Steps to Fully Fix

1. ✅ **Close application**
2. ✅ **Open Package Manager Console** (Tools → NuGet Package Manager → Package Manager Console)
3. ✅ **Set Default Project** to `QLGYM.DAL`
4. ✅ **Run:**
   ```powershell
   Add-Migration AddAnhDaiDienToNguoiDung
   Update-Database
   ```
5. ✅ **Restart application**

The avatar feature will work perfectly after migration!
