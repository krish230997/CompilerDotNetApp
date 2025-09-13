<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Compiler.aspx.cs" Inherits="Compiler.Compiler" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Code Compiler</title>
    <!-- Bootstrap CSS -->
    <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-JcKb8q3iqJ61gNV9KGb8thSsNjpSL0n8PARn9HuZOnIxN0hoP+VmmDGMN5t9UJ0Z" crossorigin="anonymous">
    <style>
    .no-select {
        -webkit-touch-callout: none; /* iOS Safari */
        -webkit-user-select: none; /* Safari */
        -khtml-user-select: none; /* Konqueror HTML */
        -moz-user-select: none; /* Old versions of Firefox */
        -ms-user-select: none; /* Internet Explorer/Edge */
        user-select: none; /* Non-prefixed version, currently supported by Chrome, Edge, Opera and Firefox */
    }

    /* Style the summary text */
summary {
  cursor: pointer;
  font-weight: bold;
}

/* Style the content inside the details when it's open */
details[open] {
  background-color: #f0f0f0;
  border: 1px solid #ccc;
  padding: 10px;
}

       </style>

</head>


<body>
    
    <h1 class="text-center mt-5">MBS Machine Test</h1>

    
    <form id="form1" runat="server" class="container mt-5">
        <div>
            <div id="timerDisplay" class="text-center mb-3" style="color: red;"></div> <!-- Timer display div -->
            <asp:Button ID="csharpButton" runat="server" Text="C#" OnClick="csharpButton_Click" CssClass="btn btn-primary mr-2" />
            &nbsp;<asp:Button ID="javaButton" runat="server" Text="Java" OnClick="javaButton_Click" CssClass="btn btn-primary" />
            &nbsp;
            <asp:Button ID="javascriptButton" runat="server" Text="JavaScript" OnClick="javascriptButton_Click" CssClass="btn btn-primary" /> <!-- New JavaScript button -->
            <asp:TextBox ID="codeTextBox" runat="server" TextMode="MultiLine" CssClass="form-control no-select" Rows="15" placeholder="Enter code..." ValidateRequestMode="Disabled"></asp:TextBox>
            <br />
            <asp:Button ID="compileButton" runat="server" Text="Run" OnClick="compileButton_Click" CssClass="btn btn-primary" />
            <asp:Button ID="proceedButton" runat="server" Text="Proceed" OnClick="proceedButton_Click" CssClass="btn btn-success ml-2" Enabled="false" />
            <asp:Button ID="submitButton" runat="server" Text="Finish Test" OnClick="submitButton_Click" CssClass="btn btn-warning ml-2" Enabled="false" />
            &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;
            <details>
    <summary>Click here to see Test Questions</summary>
    <ul>
      <li>Declare 5 elements in Array and copy the duplicate element list into another array.
	[Ex.1,2,1,3,2   --> O/P: 1,2]
</li>
      <li>Consider any file name let say (Test.html) and check whether the file extension is correct or not
	It will accept only .java extension else will show the invalid extension.[Note : here file name can be anything]

</li>
      <li>Declare 5 elements like (5,8,4,6,7) and perform sorting Mechanism on that elements to display 3rd Highest element [Use Nested Loop only, inbuilt functions are not allowed like sorted,min,max,etc]</li>
    
    <li>Given an array of integers where each element appears twice except for one element which appears only once. Write a code to return the element that appears only once in the array [3, 5, 2, 4, 3, 4, 2]</li>
    
    <li>Write code to reverse given string without using inbuilt function.[Ex. str="Hello"  --> O/P: olleH]</li>
    </ul>
  </details>
            <br />
            <asp:Label ID="resultLabel" runat="server" Text="" CssClass="mt-3"></asp:Label>
            <br />

        </div>
    </form>

    <div class="container mt-5">
        <hr />
        <footer>
            
        </footer>
    </div>



    <!-- Bootstrap JS (optional, if you need Bootstrap JavaScript components) -->
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js" integrity="sha384-pzjw8f+xcBq5E5rXs3tn6cWV6XpoqKtfmG5LuzytM6gt/sM+76PVCmYlGD9wB6Vw" crossorigin="anonymous"></script>
    
    <!-- JavaScript to close the tab when switched away -->
     <script>
         // Start the timer when the page loads
        

         window.onload = function () {
             startTimer();
         };

         // Function to start the timer
         function startTimer() {
             var startTime = sessionStorage.getItem("startTime");
             if (!startTime) {
                 // Set the start time only if it's not already set
                 startTime = Date.now();
                 sessionStorage.setItem("startTime", startTime);
             }

             var timerInterval = setInterval(function () {
                 var currentTime = Date.now();
                 var elapsedTime = currentTime - startTime;
                 var timeLimit = 60 * 60 * 1000; // 30 minutes

                 var remainingTime = timeLimit - elapsedTime;
                 if (remainingTime <= 0) {
                     clearInterval(timerInterval); // Clear the interval when time is up
                     document.getElementById('<%= submitButton.ClientID %>').click(); // Trigger submit button click event
                     sessionStorage.removeItem("startTime"); // Remove start time from session storage
                     window.location.href = 'Default.aspx';
                 }

                 var minutes = Math.floor((remainingTime % (1000 * 60 * 60)) / (1000 * 60));
                 var seconds = Math.floor((remainingTime % (1000 * 60)) / 1000);

                 document.getElementById("timerDisplay").innerText = "Time Remaining: " + minutes + "m " + seconds + "s";
             }, 1000); // Update timer every second (1000 milliseconds)
         }

         // Function to disable text selection and enable cursor placement
         function handleTextBoxClick(event) {
             // Disable text selection
             event.preventDefault();

             // Get clicked line number
             var lineHeight = this.scrollHeight / this.rows;
             var lineNum = Math.floor(event.offsetY / lineHeight);

             // Set cursor position
             var text = this.value;
             var cursorPos = 0;
             for (var i = 0; i < lineNum && cursorPos < text.length; i++) {
                 cursorPos = text.indexOf('\n', cursorPos) + 1;
             }
             this.setSelectionRange(cursorPos, cursorPos);
             this.focus();
         }

         // Add click event listener to the codeTextBox
         document.getElementById("codeTextBox").addEventListener("click", handleTextBoxClick);

         // Function to handle paste event
         function handlePaste(event) {
             // Prevent default paste behavior
             event.preventDefault();
         }

         // Add paste event listener to the codeTextBox
         document.getElementById("codeTextBox").addEventListener("paste", handlePaste);

         // Function to handle copy event
         function handleCopy(event) {
             // Prevent default paste behavior
             event.preventDefault();
         }

         // Add paste event listener to the codeTextBox
         document.getElementById("codeTextBox").addEventListener("copy", handleCopy);

         // Function to disable Ctrl+C functionality
         function disableCopy(event) {
             if (event.ctrlKey && event.key === 'c') {
                 event.preventDefault();
             }
         }

         // Add keydown event listener to the codeTextBox
         document.getElementById("codeTextBox").addEventListener("keydown", disableCopy);

     </script>
</body>
</html>



