<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="GenericErrorsPage.aspx.vb"
    Inherits="CMScholarship.GenericErrorsPage1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<head id="Head1" runat="server">
    <title>Mukhyamantri Yuva Swavalamban Yojana</title>
    <meta http-equiv="Expires" content="0">
    <meta http-equiv="Cache-Control" content="no-cache">
    <meta http-equiv="Pragma" content="no-cache">
    <noscript>
        <div style="font-size: 25px; top: 0px; left: 0px; color: White; width: 100%; height: 100%;
            position: absolute; background-color: #000000; opacity: 0.7; vertical-align: middle;
            padding-top: 300px; text-align: center; z-index: 1005;">
            Javascript is disabled.<br />
            Please Enable browser javascript first and then hit F5.
        </div>
    </noscript>
    <style type="text/css">
        .topnav
        {
            background-color: #561420;
            overflow: hidden;
        }
        .img
        {
            margin-top: 1%;
            margin-left: 1%;
            margin-right: 1%;
            position: absolute;
            top: 10px;
            left: 32px;
            height: 5vw;
        }
        /* Header/Blog Title */
        body
        {
            /*       font-family: Arial;
            font-size: x-large;
            padding: 0px;
            background: #f1f1f1;
            background-color: #fff;
            background-image: url(Images/subtle_orange_emboss.png);
            background-repeat: repeat;
            margin: 5px 20px 20px 20px;
            padding: 0px 0px 0px 0px;*/
            min-width: 300px;
            min-height: 700px;
            box-shadow: 10px 10px 5px grey;
        }
        
        .header
        {
            padding: 0px;
            text-align: left;
            border: 5px solid #561420;
            background: #fff;
            box-shadow: 10px 10px 5px grey;
            margin: 0px 0px 0px 0px;
            padding: 0px 0px 0px 0px;
            background-image: linear-gradient(to right, #561420 , #561420 , #561420 , white);
            background-color: #561420;
            font-size: 100px; /*text-shadow: 1px 1px #561420;*/ /*margin-bottom :20px;*/ /*background-image: url(Images/subtle_orange_emboss.png);
  background-repeat:repeat;*/ /*background-image: url(Images/what-the-hex.png);
  background-repeat:repeat;*/
        }
        
        .header h1
        {
            /*text-shadow: 1px 1px 2px black, 0 0 25px #561420, 0 0 5px darkblue;*/
            text-shadow: 2px 2px 3px black, 0 0 25px #561420, 0 0 6px grey;
            font-size: 3vw;
            font-family: 'Times New Roman';
            font-weight: 100;
            text-emphasis-color: aqua;
            color: #F6C103;
            -webkit-margin-before: 0em;
            -webkit-margin-after: 0em;
            padding: 0px 0px 0px 10%;
            margin: 0px 0px 0px 2%;
        }
        
        .header h2
        {
            /*position:relative;*/ /*bottom:150px;
       left:150px;*/
            color: #CBC7C8;
            font-size: 1vw;
            padding: 5px 0px 5px 10%;
            margin: 10px 0px 10px 2%;
            font-family: 'Times New Roman';
            text-shadow: 2px 2px 3px black, 0 0 25px #561420, 0 0 6px grey;
        }
        /* Style the top navigation bar */
        
        /* Style the links inside the navigation bar */
        .topnav a
        {
            float: left;
            display: block;
            color: #f2f2f2;
            text-align: center;
            padding: 14px 16px;
            text-decoration: none;
            font-size: 17px;
        }
        
        /* Add an active class to highlight the current page */
        .active
        {
            background-color: #561420;
            color: white;
        }
        
        /* Hide the link that should open and close the topnav on small screens */
        .topnav .icon
        {
            display: none;
        }
        
        /* Dropdown container - needed to position the dropdown content */
        .dropdown
        {
            float: right;
            overflow: hidden;
        }
        
        /* Style the dropdown button to fit inside the topnav */
        .dropdown .dropbtn
        {
            font-size: 17px;
            border: none;
            outline: none;
            color: white;
            padding: 14px 16px;
            background-color: inherit;
            font-family: inherit;
            margin: 0;
        }
        
        /* Style the dropdown content (hidden by default) */
        .dropdown-content
        {
            display: none;
            position: absolute;
            background-color: #f9f9f9;
            min-width: 160px;
            box-shadow: 0px 8px 16px 0px rgba(0,0,0,0.2);
            z-index: 1;
        }
        
        /* Style the links inside the dropdown */
        .dropdown-content a
        {
            float: none;
            color: black;
            padding: 12px 16px;
            text-decoration: none;
            display: block;
            text-align: left;
        }
        
        /* Add a dark background on topnav links and the dropdown button on hover */
        .topnav a:hover, .dropdown:hover .dropbtn
        {
            background-color: #F6C103;
            color: #561420;
        }
        
        /* Add a grey background to dropdown links on hover */
        .dropdown-content a:hover
        {
            background-color: #561420;
            color: white;
        }
        
        /* Show the dropdown menu when the user moves the mouse over the dropdown button */
        .dropdown:hover .dropdown-content
        {
            display: block;
        }
        
        .noticetitle
        {
            color: #561420;
            background-color: #F6C103;
            border: solid 2px #561420;
            height: 10px;
        }
        
        .simtext
        {
            border: solid 1px #561420;
            width: 100%;
            height: 458px;
            background-image: url('Images/vivek_jpg1.jpg');
            background-position: 0px;
            background-repeat: no-repeat;
            background-position: right;
            font-family: '@Arial Unicode MS';
        }
        
        
        
        
        
        .marqtext
        {
            font-size: medium;
            color: Blue;
        }
        
        
        .footer
        {
            position: relative;
            padding: 10px;
            text-align: center;
            background: #561420;
            margin-top: 12px;
            box-shadow: 10px 10px 5px grey;
            font-size: medium;
            color: White;
        }
        /* When the screen is less than 600 pixels wide, hide all links, except for the first one ("Home"). Show the link that contains should open and close the topnav (.icon) */
        @media screen and (max-width: 600px)
        {
            .topnav a:not(:first-child), .dropdown .dropbtn
            {
                display: none;
            }
            .topnav a.icon
            {
                float: right;
                display: block;
            }
        
        }
        
        /* The "responsive" class is added to the topnav with JavaScript when the user clicks on the icon. This class makes the topnav look good on small screens (display the links vertically instead of horizontally) */
        @media screen and (max-width: 600px)
        {
        
            .topnav.responsive
            {
                position: relative;
            }
            .topnav.responsive a.icon
            {
                position: absolute;
                right: 0;
                top: 0;
            }
            .topnav.responsive a
            {
                float: none;
                display: block;
                text-align: left;
            }
            .topnav.responsive .dropdown
            {
                float: none;
            }
            .topnav.responsive .dropdown-content
            {
                position: relative;
            }
            .topnav.responsive .dropdown .dropbtn
            {
                display: block;
                width: 100%;
                text-align: left;
            }
            .footer
            {
                font-size: xx-small;
            }
            #header .container
            {
                width: 100%;
            }
            #header h1
            {
                padding-left: 3%;
            }
            .simtext
            {
                font-size: small;
                padding: 0px 0px 0px 0px;
                margin: 0px 0px 0px 0px;
            }
        
            .marqtext
            {
                font-size: small;
            }
            .header h1
            {
                text-shadow: 2px 2px 3px black, 0 0 25px #561420, 0 0 6px grey;
                text-emphasis-color: black;
                color: #F6C103; /*text-shadow: 1px 1px 2px black, 0 0 25px #561420, 0 0 5px darkblue;*/
                font-size: 12px;
                font-family: 'Times New Roman';
                font-weight: 100;
                padding: 0px 0px 0px 10%;
                margin: 0px 0px 0px 3%;
            }
        
            .header h2
            {
                color: #CBC7C8;
                font-family: 'Times New Roman';
                text-shadow: 2px 2px 3px black, 0 0 25px #561420, 0 0 6px grey; /*text-shadow: 1px 1px 2px black, 0 0 25px #561420, 0 0 5px darkblue;*/
                font-size: 8px;
                padding: 2px 0px 2px 10%;
                margin: 5px 0px 5px 3%;
            }
            .img
            {
                margin-top: 10px;
                margin-left: 15px;
                position: absolute;
                top: 5px;
                left: 5px;
                height: 30px;
            }
        
        }
    </style>
    <script type="text/javascript">
        function myFunction() {
            var x = document.getElementById("myTopnav");
            if (x.className === "topnav") {
                x.className += " responsive";
            } else {
                x.className = "topnav";
            }
        }
    </script>
</head>
<body>
    <form id="Form1" runat="server" method="post" autocomplete="off">
    <div class="header">
        <img class="img" src="https://mysy.guj.nic.in/ssip/Images/Emblem.png" class="img"
            alt="" />
        <h1>
            Mukhyamantri Yuva Swavalamban Yojana</h1>
        <h2>
            Education Department, Gujarat State.</h2>
    </div>
    <div style="vertical-align: middle;">
        <table>
            <tr>
                <td>
                </td>
            </tr>
            <tr>
                <td>
                </td>
            </tr>
            <tr>
                <td>
                </td>
            </tr>
            <tr>
                <td>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Italic="True"
                        Font-Size="XX-Large" ForeColor="#FF3300"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Italic="True"
                        Font-Size="XX-Large" ForeColor="#FF3300"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label3" runat="server" Font-Bold="True" Font-Italic="True"
                        Font-Size="XX-Large" ForeColor="#FF3300"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html> 