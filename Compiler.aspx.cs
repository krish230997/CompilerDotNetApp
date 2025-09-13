using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Reflection;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ClearScript.V8;





namespace Compiler
{
    public partial class Compiler : System.Web.UI.Page
    {
        SqlConnection conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            string cnf = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn= new SqlConnection(cnf);
            conn.Open();
            submitButton.Enabled = true;
        }

        protected void csharpButton_Click(object sender, EventArgs e)
        {
            // Set the C# code snippet in the codeTextBox
            codeTextBox.Text = @"using System;

                namespace Compiler
                {
                    public class HelloWorld
                    {
                        public static void Main(string[] args)
                        {
                            Console.WriteLine(""Hello, C#!"");
                        }
                    }
                }";
        }

        protected void javaButton_Click(object sender, EventArgs e)
        {
            // Set the Java code snippet in the codeTextBox
            codeTextBox.Text = @"public class HelloWorld {
                public static void main(String[] args) {
                    System.out.println(""Hello, Java!"");
                }
            }";
        }

        protected void javascriptButton_Click(object sender, EventArgs e)
        {
            // Set the JavaScript code snippet in the codeTextBox
            codeTextBox.Text = @"console.log('Hello, JavaScript!');";
        }


        public void checkcode()
        {
            
            try
            {
                string code = codeTextBox.Text;
                string language = DetectLanguage(code);

                CodeDomProvider codeProvider;
                CompilerParameters compilerParams = new CompilerParameters();
                CompilerResults results;

                if (language == "C#")
                {
                    codeProvider = CodeDomProvider.CreateProvider("CSharp");
                    compilerParams = new CompilerParameters();
                    compilerParams.GenerateExecutable = false;
                    compilerParams.GenerateInMemory = true;
                    results = codeProvider.CompileAssemblyFromSource(compilerParams, codeTextBox.Text);

                    if (results.Errors.Count > 0)
                    {
                        string errors = "";
                        foreach (CompilerError error in results.Errors)
                        {
                            errors += $"Line {error.Line}: {error.ErrorText}<br/>";
                        }
                        resultLabel.Text = $"Compilation failed:<br/>{errors}";
                        resultLabel.ForeColor = System.Drawing.Color.Red;
                        proceedButton.Enabled = false;
                       
                    }
                    else
                    {
                        resultLabel.Text = "Compilation successful!<br/>";
                        resultLabel.ForeColor = System.Drawing.Color.Green;
                        proceedButton.Enabled = true;

                        StringWriter outputWriter = new StringWriter();
                        Console.SetOut(outputWriter);

                        Type compiledType = results.CompiledAssembly.GetType("Compiler.HelloWorld");
                        if (compiledType != null)
                        {
                            object instance = Activator.CreateInstance(compiledType);
                            MethodInfo mainMethod = compiledType.GetMethod("Main", BindingFlags.Static | BindingFlags.Public, null, new[] { typeof(string[]) }, null);
                            if (mainMethod != null)
                            {
                                mainMethod.Invoke(instance, new object[] { new string[] { } });
                            }
                            else
                            {
                                resultLabel.Text += "Main method not found.";
                            }
                        }

                        string output = outputWriter.ToString();
                        resultLabel.Text += $"Output:<br/>{output}";
                    }
                }
                else if (language == "Java")
                {
                    string codeFilePath = Path.Combine(Server.MapPath("~/Temp"), "HelloWorld.java");
                    File.WriteAllText(codeFilePath, code);
                    CompileJava(codeFilePath);
                }
                else if (language == "JavaScript")
                {

                    using (var engine = new V8ScriptEngine())
                    {
                        // Capture standard output
                        var outputWriter = new StringWriter();
                        engine.AddHostObject("console", new ConsoleWrapper(outputWriter));

                        engine.Execute(code);
                        var output = outputWriter.ToString(); // Retrieve standard output

                        resultLabel.Text = $"Output:<br/>{output}";
                        proceedButton.Enabled = true;
                        

                    }

                }
                else
                {
                    resultLabel.Text = "Unsupported language.";
                    resultLabel.ForeColor = System.Drawing.Color.Red;
                    proceedButton.Enabled = false;
                    return;
                }

            }
            catch (Exception ex)
            {

                resultLabel.Text = $"An error occurred: {ex.Message}";
                resultLabel.ForeColor = System.Drawing.Color.Red;
                proceedButton.Enabled = false;

            }
        }
        protected void compileButton_Click(object sender, EventArgs e)
        {

            checkcode();
        }

        // Helper class to capture console output
        public class ConsoleWrapper
        {
            private StringWriter _outputWriter;

            public ConsoleWrapper(StringWriter outputWriter)
            {
                _outputWriter = outputWriter;
            }

            public void log(object obj)
            {
                _outputWriter.WriteLine(obj?.ToString());
            }
        }


        private void CompileJava(string codeFilePath)
        {
            string javaCompilerPath = "javac";
            string arguments = $"\"{codeFilePath}\""; 
            Process process = new Process();
            process.StartInfo.FileName = javaCompilerPath;
            process.StartInfo.Arguments = arguments;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;

            process.Start();
            process.WaitForExit();

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            if (process.ExitCode == 0)
            {
                resultLabel.Text = $"Compilation successful!<br/>";
                resultLabel.ForeColor = System.Drawing.Color.Green;
                proceedButton.Enabled = true;


                // Execute the compiled Java code
                ExecuteJava(codeFilePath.Replace(".java", ".class"));
            }
            else
            {
                resultLabel.Text = $"Compilation failed: {error}";
                resultLabel.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void ExecuteJava(string compiledFilePath)
        {
            string javaInterpreterPath = "java"; 
            string className = Path.GetFileNameWithoutExtension(compiledFilePath);
            string arguments = $"{className}";

            Process process = new Process();
            process.StartInfo.FileName = javaInterpreterPath;
            process.StartInfo.Arguments = arguments;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.WorkingDirectory = Path.GetDirectoryName(compiledFilePath);

            process.Start();
            process.WaitForExit();

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            if (process.ExitCode == 0)
            {
                resultLabel.Text += $"Output:<br/>{output}";
            }
            else
            {
                resultLabel.Text += $"Execution failed: {error}";
            }
        }

       


        private string DetectLanguage(string code)
        {
            // For simplicity, let's assume the code starts with specific keywords.
            if (code.TrimStart().StartsWith("using") || code.TrimStart().StartsWith("namespace") || code.TrimStart().StartsWith("class"))
            {
                return "C#";
            }
            else if (code.TrimStart().StartsWith("import") || code.TrimStart().StartsWith("class") || code.TrimStart().StartsWith("public"))
            {
                return "Java";
            }
            else if (code.TrimStart().StartsWith("function") || code.TrimStart().StartsWith("const") || code.TrimStart().StartsWith("let") || code.TrimStart().StartsWith("var") || code.TrimStart().StartsWith("console"))
            {
                return "JavaScript";
            }
            else
            {
                return "Unsupported";
            }
        }

        protected void proceedButton_Click(object sender, EventArgs e)
        {

            try
            {
                

                // Retrieve email from cookies
                string email = GetEmailFromCookies();

                // Check if the code is already associated with the email
                if (IsCodeExistsForEmail(email, codeTextBox.Text))
                {
                    // Code already exists, no points added
                    resultLabel.Text += $"<br/>Code is already Added, Kindly go for next code.";
                    resultLabel.ForeColor = System.Drawing.Color.Blue;
                    submitButton.Enabled = true;
                    return; // Exit the method
                }
                if (codeTextBox.Text != "")
                {
                    
                    int currentPoints = GetCurrentPoints();
                    int newPoints = currentPoints + 5;
                    // If the code is not associated, insert the email and code into the database
                    StoreCodeInDatabase(email, codeTextBox.Text);

                // Update points
                SetNewPoints(newPoints);
                
                    resultLabel.Text += $"<br/>Successfully added 5 points. Total points: {newPoints}";
                    resultLabel.ForeColor = System.Drawing.Color.Green;
                    submitButton.Enabled = true;
                    codeTextBox.Text = "";
                    Response.Redirect("Compiler.aspx");
                }
                
                
            }
            catch (Exception ex)
            {
                resultLabel.Text += $"<br/>An error occurred while adding points: {ex.Message}";
                resultLabel.ForeColor = System.Drawing.Color.Red;
            }
        }

        


        private bool IsCodeExistsForEmail(string email, string code)
        {
            // Query to check if the code is already associated with the provided email
            //string connectionString = "Data Source=DESKTOP-FROJFGN\\SQLEXPRESS;Initial Catalog=demo;Integrated Security=True;Encrypt=False";
            string query = "SELECT COUNT(*) FROM UserCodes WHERE Email = @Email AND Code = @Code";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@Code", code);
                    
                    int count = (int)command.ExecuteScalar();
                    return count > 0; // Return true if count is greater than 0, indicating code exists
                }
        }


        private void StoreCodeInDatabase(string email, string code)
        {
            // Store the email and code in the database
            //string connectionString = "Data Source=DESKTOP-FROJFGN\\SQLEXPRESS;Initial Catalog=demo;Integrated Security=True;Encrypt=False";
            string query = "INSERT INTO UserCodes (Email, Code) VALUES (@Email, @Code)";


                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@Code", code);
                    
                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {

                        Console.WriteLine("Code inserted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("No rows affected. Code insertion failed.");
                    }
                }
            
        }


        private int GetCurrentPoints()
        {
            int currentPoints = 0;
            if (Session["Points"] != null)
            {
                currentPoints = Convert.ToInt32(Session["Points"]);
            }
            return currentPoints;
        }

        private void SetNewPoints(int points)
        {
            Session["Points"] = points;
        }

        protected void submitButton_Click(object sender, EventArgs e)
        {
            try
            {
                int totalPoints = GetCurrentPoints();

                string email = GetEmailFromCookies();

                StoreInDatabase(email, totalPoints);

                Session.Clear();

                resultLabel.Text = "Points submitted successfully!";
                resultLabel.ForeColor = System.Drawing.Color.Green;
                if (totalPoints >= 20)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Congratulations! You have Successfully Completed Test with Score '+'"+totalPoints+"'+' Points'); window.location.href = 'Default.aspx';", true);
                }

                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Sorry!You have Failed in Test.'); window.location.href = 'Default.aspx';", true);

                }

            }
            catch (Exception ex)
            {
                resultLabel.Text = $"An error occurred while submitting points: {ex.Message}";
                resultLabel.ForeColor = System.Drawing.Color.Red;
            }
        }

        private string GetEmailFromCookies()
        {
            HttpCookie cookie = Request.Cookies["UserEmail"];
            if (cookie != null)
            {
                return cookie.Value;
            }
            return string.Empty;
        }

        private void StoreInDatabase(string email, int totalPoints)
        {
            //string connectionString = "Data Source=DESKTOP-FROJFGN\\SQLEXPRESS;Initial Catalog=demo;Integrated Security=True;Encrypt=False";
            string result;
            string query = "INSERT INTO UserPoints (Email, Points) VALUES (@Email, @Points)";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@Points", totalPoints);    

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                    if (totalPoints >= 20)
                    {
                        result = "Successfull";
                    }
                    else
                    {
                        result = "UnSuccessfull";
                    }

                    //Console.WriteLine("Data inserted successfully.");
                    MailMessage mail = new MailMessage();
                    mail.From = new MailAddress("khelojikrish@gmail.com");
                    mail.To.Add("tanmay@masstechbusiness.com");
                    mail.Subject = "Result of Machine Test";
                    mail.Body = $"Candidate Email ID : {email}\nTotal Score : {totalPoints}/25\nResult : {result}";

                    SmtpClient smtpClient = new SmtpClient("smtp.gmail.com");
                    smtpClient.Port = 587;
                    smtpClient.Credentials = new NetworkCredential("khelojikrish@gmail.com", "pcrluqlodjnnhgmj");

                    smtpClient.EnableSsl = true;

                    smtpClient.Send(mail);
                    Console.WriteLine("Data inserted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("No rows affected. Data insertion failed.");
                    }
                }   
        }
    }
}