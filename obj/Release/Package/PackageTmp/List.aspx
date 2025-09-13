<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="List.aspx.cs" Inherits="Compiler.List" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Product Search</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f4f4;
            margin: 0;
            padding: 0;
        }
        .container {
            max-width: 800px;
            margin: 20px auto;
            padding: 20px;
            background-color: #fff;
            border-radius: 8px;
            box-shadow: 0px 0px 10px rgba(0, 0, 0, 0.1);
        }
        h2 {
            text-align: center;
            margin-bottom: 20px;
            color: #333333;
        }
        .search-container {
            display: flex;
            align-items: center;
            justify-content: center;
            margin-bottom: 20px;
        }
        .search-container input[type="text"] {
            width: 70%;
            padding: 10px;
            border: 1px solid #ccc;
            border-radius: 4px;
            box-sizing: border-box;
            font-size: 16px;
        }
        .search-container button {
            width: 25%;
            padding: 10px;
            background-color: #4CAF50;
            color: white;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-size: 16px;
            transition: background-color 0.3s ease;
        }
        .search-container button:hover {
            background-color: #45a049;
        }
        .gridview {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }
        .gridview th, .gridview td {
            padding: 10px;
            border: 1px solid #ddd;
            text-align: left;
        }
        .gridview th {
            background-color: #333;
            color: white;
        }
        .gridview tr:nth-child(even) {
            background-color: #f2f2f2;
        }
        .gridview tr:hover {
            background-color: #ddd;
        }
        .message {
            color: red;
            text-align: center;
            margin-top: 10px;
        }
        @media (max-width: 600px) {
            .search-container {
                flex-direction: column;
            }
            .search-container input[type="text"], .search-container button {
                width: 100%;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Email Search</h2>
            <div class="search-container">
                <asp:TextBox ID="TextBox1" runat="server" placeholder="Enter Email"></asp:TextBox>
                <asp:Button ID="Button1" runat="server" Text="Search" OnClick="Button1_Click" />
            </div>
            <asp:GridView ID="GridView1" runat="server" CssClass="gridview" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="id" HeaderText="ID" />
                    <asp:BoundField DataField="Email" HeaderText="Email ID" />
                    <asp:BoundField DataField="Points" HeaderText="Points" />
                </Columns>
            </asp:GridView>
            <div class="message">
                <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
            </div>
        </div>
    </form>
    <script>
        function searchProducts() {
            var textBox = document.getElementById('<%= TextBox1.ClientID %>');
            if (textBox.value.length > 1) {
                document.getElementById('<%= lblMessage.ClientID %>').innerText = ""; // Clear previous message
                __doPostBack('<%= Button1.UniqueID %>', ''); // Trigger server-side click event
            } else {
                document.getElementById('<%= lblMessage.ClientID %>').innerText = "Please enter a search query with more than one character.";
            }
        }
    </script>
</body>
</html>
