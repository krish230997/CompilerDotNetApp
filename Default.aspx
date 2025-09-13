<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Compiler.Default" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Exam Application</title>
    <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-JcKb8q3iqJ61gNV9KGb8thSsNjpSL0n8PARn9HuZOnIxN0hoP+VmmDGMN5t9UJ0Z" crossorigin="anonymous">
    <style>
        #formContainer {
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
        }

        #formContainer div {
            text-align: center;
        }

        .error-message {
            color: red;
            font-weight: bold;
        }

    </style>
</head>
<body>
   <div class="alert alert-success" role="alert" style="width:40%;position:absolute;left:30%">
  <h4 class="alert-heading"><b>Instructions :</b> </h4>
  <p></p>
  <hr>
  <p class="mb-0">Each question in this test is worth 5 points. To pass the test, you must achieve a minimum of 20 points.</p>
    <hr>
  <p class="mb-0">This test consists of a total of 5 questions. Please ensure that you answer all 5 questions completely and thoroughly. </p>
       <hr />
       <p class="mb-0">test-takers about the time limit and automatic closure after 1 hour.</p>
    <hr />
       <p class="mb-0">Failure to complete any question may result in a deduction of marks.</p>

    
</div>
    <br /><br /><br /><br /><br /><br />
    <div id="formContainer">
        <form id="form1" runat="server">
        <h1 class="text-center">MBS Machine Test</h1><br />
            <div class="form-group">
                
                <asp:TextBox ID="txtEmail" runat="server" placeholder="Enter Your Email ID" CssClass="form-control"></asp:TextBox>
            </div>
            <br />
            <asp:Label ID="lblErrorMessage" runat="server" CssClass="error-message" Visible="false"></asp:Label>
            <div>
                <asp:Button ID="btnBeginExam" runat="server" Text="Start Test" OnClick="btnBeginExam_Click" CssClass="btn btn-primary" />
            </div>
        </form>
    </div>
</body>
</html>
