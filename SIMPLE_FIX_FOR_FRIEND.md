# ?? **SIMPLE FIX FOR YOUR FRIEND**

## ?? **Problem:**
Getting `MySQLException` errors - can't see courses or attendance in student dashboard

## ? **Solution:**

### **Option 1: Edit Configuration File (EASIEST)**

1. **Go to this folder:**
   ```
   D:\Projects\EduLog\bin\Debug\net8.0-windows\
   ```

2. **Open file:** `appsettings.json` with Notepad

3. **Change this line:**
   ```json
   "Password": "",
   ```
   **To:**
   ```json
   "Password": "YOUR_MYSQL_PASSWORD",
   ```

4. **Save file**

5. **Run EduLog.exe again**

**DONE!** ?

---

### **Option 2: Create Config File Manually**

If `appsettings.json` doesn't exist:

1. **Create new file** named `appsettings.json` in:
 ```
   D:\Projects\EduLog\bin\Debug\net8.0-windows\
   ```

2. **Paste this content:**
   ```json
   {
     "DatabaseConnection": {
   "Server": "localhost",
    "Port": "3306",
       "Database": "edulog_db",
       "UserId": "root",
       "Password": "YOUR_MYSQL_PASSWORD_HERE",
       "ConnectionTimeout": "30"
     },
     "AppSettings": {
       "ApplicationName": "EduLog - Student Attendance System",
    "Version": "1.0.0"
     }
   }
   ```

3. **Replace** `YOUR_MYSQL_PASSWORD_HERE` with actual MySQL password

4. **Save file**

5. **Run EduLog.exe**

**DONE!** ?

---

## ?? **Example:**

If MySQL password is `mypassword123`:

```json
{
  "DatabaseConnection": {
    "Server": "localhost",
    "Port": "3306",
    "Database": "edulog_db",
    "UserId": "root",
    "Password": "mypassword123",
    "ConnectionTimeout": "30"
  },
  "AppSettings": {
    "ApplicationName": "EduLog - Student Attendance System",
    "Version": "1.0.0"
  }
}
```

---

## ? **Verification:**

After editing:

1. Run `EduLog.exe`
2. Login as: `STU001` / `password123`
3. Check dashboard - should see:
   - ? 6 enrolled courses
   - ? Attendance records
   - ? Grades
   - ? No errors!

---

## ?? **Common Mistakes:**

### **Wrong:**
```json
"Password": YOUR_PASSWORD,     ? Missing quotes
"Password": "my password",? Has space in middle
"Password" "mypassword123",    ? Missing colon :
```

### **Correct:**
```json
"Password": "mypassword123", ? Perfect!
"Password": "",        ? Empty is OK if no password
"Password": "My_Pass_123!",    ? Special chars OK
```

---

## ?? **Quick Check:**

**MySQL password is empty?**
```json
"Password": "",
```

**MySQL password has value?**
```json
"Password": "your_actual_password",
```

---

## ?? **File Location:**

The `appsettings.json` file should be in **the same folder as EduLog.exe**:

```
EduLog/
??? EduLog.exe          ? Your application
??? appsettings.json    ? Configuration file (edit this!)
??? MySql.Data.dll
??? Other DLL files...
```

---

## ?? **That's It!**

**No code changes needed!**  
**No recompiling needed!**  
**Just edit one file!**  

Your friend can configure their database by simply editing a JSON file!

---

**Version:** 2.1  
**Last Updated:** January 27, 2025  
**Status:** Simple Solution ?
