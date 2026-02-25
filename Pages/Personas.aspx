<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="Personas.aspx.cs"
Inherits="Evaluacion_1.Pages.Personas" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Gestión de Personas</title>
    <link href="../Styles/Personas.css" rel="stylesheet" />
</head>
<body>

<form id="form1" runat="server">

<h2>Registro de Personas</h2>

Nombre:
<asp:TextBox ID="txtNombre" runat="server" />
<asp:RequiredFieldValidator runat="server"
ControlToValidate="txtNombre"
ErrorMessage="Requerido"
ForeColor="Red" />
<br />

Apellido:
<asp:TextBox ID="txtApellido" runat="server" />
<asp:RequiredFieldValidator runat="server"
ControlToValidate="txtApellido"
ErrorMessage="Requerido"
ForeColor="Red" />
<br />

Correo:
<asp:TextBox ID="txtCorreo" runat="server" />
<asp:RequiredFieldValidator runat="server"
ControlToValidate="txtCorreo"
ErrorMessage="Requerido"
ForeColor="Red" />
<asp:RegularExpressionValidator runat="server"
ControlToValidate="txtCorreo"
ValidationExpression="\w+@\w+\.\w+"
ErrorMessage="Correo inválido"
ForeColor="Red" />
<br />

Teléfono:
<asp:TextBox ID="txtTelefono" runat="server" />
<br />

Dirección:
<asp:TextBox ID="txtDireccion" runat="server" />
<br /><br />

<asp:Button ID="btnGuardar" runat="server"
Text="Guardar"
OnClick="btnGuardar_Click" />

<br /><br />

<asp:GridView ID="gridPersonas" runat="server" AutoGenerateColumns="true" />

</form>
</body>
</html>