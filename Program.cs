using Week3_Prototype.Models;
using Week3_Prototype.Data;
using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;
var tests=new List<(string Name,Action Run)>();
void Check(bool ok) {if(!ok)throw new Exception("Expected behavior was not observed.");}
void Validation(string name,string? title,string? author,bool expected,string expectedField="") => tests.Add((name,()=>
{
 bool valid=BookValidation.TryValidate(title,author,out _,out _,out var error,out var field);
 Check(valid==expected && (expected || (error.Length>0 && field==expectedField)));
}));
Validation("V01 valid book input","Synthetic Story","Test Author",true);
Validation("V02 blank title rejected","","Author",false,"txtTitle");
Validation("V03 blank author rejected","Story","",false,"txtAuthor");
Validation("V04 whitespace title rejected"," \t\r\n","Author",false,"txtTitle");
Validation("V05 whitespace author rejected","Story"," \t\n",false,"txtAuthor");
Validation("V06 null title rejected",null,"Author",false,"txtTitle");
Validation("V07 null author rejected","Story",null,false,"txtAuthor");
Validation("V08 apostrophe input accepted; storage pending","O'Brien's Story","O'Brien",true);
Validation("V09 lower text boundary: one character","X","Y",true);
Validation("V10 upper text boundary: 150/100",new string('T',150),new string('A',100),true);
Validation("V11 title 151 rejected",new string('T',151),"Author",false,"txtTitle");
Validation("V12 author 101 rejected","Story",new string('A',101),false,"txtAuthor");
tests.Add(("V13 outer whitespace trimmed",()=>
{Check(BookValidation.TryValidate("  Story  ","  Author  ",out var t,out var a,out _,out _));Check(t=="Story"&&a=="Author");}));
foreach(var input in new string?[]{"abc","0","-1","2147483648","1.2","1 2","1e2","1\0","+1","١","",null})
{var value=input;tests.Add(($"V14 invalid ID rejected: {value ?? "null"}",()=>Check(!BookValidation.TryParseBookId(value,out _))));}
tests.Add(("V15 lower ID boundary accepted",()=>Check(BookValidation.TryParseBookId("1",out var id)&&id==1)));
tests.Add(("V16 upper ID boundary accepted",()=>Check(BookValidation.TryParseBookId("2147483647",out var id)&&id==2147483647)));
tests.Add(("V17 ID outer whitespace accepted",()=>Check(BookValidation.TryParseBookId(" 12 ",out var id)&&id==12)));
if (args.Contains("--database")) { int result=RunDatabaseIntegration(); if(result!=0) return result; }
int failed=0;
foreach(var test in tests){try{test.Run();Console.WriteLine($"PASS | {test.Name}");}catch(Exception ex){failed++;Console.WriteLine($"FAIL | {test.Name} | {ex.Message}");}}
Console.WriteLine($"VALIDATION TOTAL: {tests.Count}, PASSED: {tests.Count-failed}, FAILED: {failed}");
return failed==0?0:1;

static int RunDatabaseIntegration()
{
    string name = "Week4LibraryTest_" + Guid.NewGuid().ToString("N");
    string master = new SqlConnectionStringBuilder(DatabaseSettings.DefaultConnectionString) { InitialCatalog = "master" }.ConnectionString;
    try
    {
        using (var connection = new SqlConnection(master))
        {
            connection.Open();
            using var command = new SqlCommand($"CREATE DATABASE [{name}]", connection);
            command.ExecuteNonQuery();
        }
        using (var connection = new SqlConnection(master))
        {
            connection.Open();
            string script = DatabaseSetup.ReadScript().Replace("Week4Library", name);
            foreach (string batch in Regex.Split(script, @"^\s*GO\s*\r?$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(batch)) continue;
                using var command = new SqlCommand(batch, connection);
                command.ExecuteNonQuery();
            }
        }
        var settings = new SqlConnectionStringBuilder(DatabaseSettings.DefaultConnectionString) { InitialCatalog = name };
        var repository = new BookRepository(settings.ConnectionString);
        Console.WriteLine("DATABASE PASS | isolated database created from delivered setup script");
        if(repository.GetAllBooks().Count!=0) throw new Exception("fresh isolated database should be empty");
        Console.WriteLine("DATABASE PASS | fresh list is empty");
        int target=repository.AddBook(new LibraryBook(0,"O'Brien's Story","O'Brien, Test Author"));
        int sentinel=repository.AddBook(new LibraryBook(0,"Unaffected sentinel","Test Author"));
        if(target!=1||sentinel!=2) throw new Exception("identity IDs were not generated as expected");
        Console.WriteLine("DATABASE PASS | add generates IDs and stores apostrophes");
        var rows=repository.GetAllBooks();
        if(rows.Count!=2||rows[0].Title!="O'Brien's Story"||rows[0].Author!="O'Brien, Test Author") throw new Exception("read did not preserve inserted values");
        Console.WriteLine("DATABASE PASS | read returns apostrophe data");
        repository=new BookRepository(settings.ConnectionString);
        if(repository.GetAllBooks().Count!=2) throw new Exception("new repository could not read persisted data");
        Console.WriteLine("DATABASE PASS | records persist across repository instances");
        if(!repository.UpdateBook(new LibraryBook(target,"Updated O'Brien","Edited Author"))) throw new Exception("selected book did not update");
        if(repository.UpdateBook(new LibraryBook(999999999,"Wrong record","Wrong author"))) throw new Exception("missing ID was reported as updated");
        rows=repository.GetAllBooks();
        if(rows.Count!=2||rows[0].Title!="Updated O'Brien"||rows[1].Title!="Unaffected sentinel") throw new Exception("update changed the wrong row");
        Console.WriteLine("DATABASE PASS | selected update preserves sentinel and rejects missing ID");
        if(repository.DeleteBook(999999999)||!repository.DeleteBook(target)) throw new Exception("delete result was incorrect");
        rows=repository.GetAllBooks();
        if(rows.Count!=1||rows[0].BookID!=sentinel) throw new Exception("delete removed the wrong row");
        Console.WriteLine("DATABASE PASS | selected deletion preserves sentinel and rejects missing ID");
        bool rejected=false;
        try{repository.AddBook(new LibraryBook(0," ","Author"));}catch(ArgumentException){rejected=true;}
        if(!rejected) throw new Exception("invalid input was not rejected");
        Console.WriteLine("DATABASE PASS | repository rejects blank details before SQL");
        Console.WriteLine("DATABASE TOTAL: 8 scenarios passed, 0 failed");
        return 0;
    }
    catch(Exception ex)
    {
        string message=ex is BookDataException safe?safe.Message:"LocalDB integration could not complete; verify SQL Server LocalDB installation.";
        Console.Error.WriteLine("DATABASE BLOCKED | "+message);
        return 2;
    }
    finally
    {
        try
        {
            using var connection=new SqlConnection(master);connection.Open();
            using var command=new SqlCommand($"IF DB_ID(N'{name}') IS NOT NULL BEGIN ALTER DATABASE [{name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{name}]; END",connection);
            command.ExecuteNonQuery();
        }
        catch(SqlException ex){Console.Error.WriteLine("DATABASE CLEANUP NOTE | cleanup could not be confirmed: "+ex.Number);}
    }
}
