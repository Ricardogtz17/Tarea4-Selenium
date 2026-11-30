using System;
using System.IO;
using System.Threading;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace TiendaTests;

[TestFixture]
public class PruebasTienda
{
    IWebDriver driver = null!;
    WebDriverWait wait = null!;
    ExtentTest test = null!;

    static ExtentReports? extent;
    static string carpetaApp = "";
    static string carpetaCapturas = "";

    // ---------- Reporte HTML ----------
    [OneTimeSetUp]
    public void IniciarReporte()
    {
        string raiz = BuscarRaiz();
        carpetaApp = Path.Combine(raiz, "App");
        string carpetaReportes = Path.Combine(raiz, "Reportes");
        carpetaCapturas = Path.Combine(carpetaReportes, "Capturas");
        Directory.CreateDirectory(carpetaCapturas);

        var spark = new ExtentSparkReporter(Path.Combine(carpetaReportes, "ReporteTarea4.html"));
        spark.Config.DocumentTitle = "Reporte de pruebas - Tarea 4";
        spark.Config.ReportName = "Pruebas Selenium - Gestor de Productos";

        extent = new ExtentReports();
        extent.AttachReporter(spark);
        extent.AddSystemInfo("Navegador", "Google Chrome");
        extent.AddSystemInfo("Lenguaje", "C# + NUnit + Selenium WebDriver");
    }

    [OneTimeTearDown]
    public void CerrarReporte() => extent!.Flush();

    static string BuscarRaiz()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "App", "login.html")))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró la carpeta App con login.html");
    }

    // ---------- Antes y después de cada prueba ----------
    [SetUp]
    public void Iniciar()
    {
        var opciones = new ChromeOptions();
        opciones.AddArgument("--start-maximized");
        driver = new ChromeDriver(opciones);
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        test = extent!.CreateTest(TestContext.CurrentContext.Test.Name);
    }

    [TearDown]
    public void Cerrar()
    {
        try { driver.SwitchTo().Alert().Accept(); } catch (NoAlertPresentException) { }

        string archivo = TestContext.CurrentContext.Test.Name + ".png";
        try
        {
            ((ITakesScreenshot)driver).GetScreenshot()
                .SaveAsFile(Path.Combine(carpetaCapturas, archivo));
        }
        catch { }

        var captura = MediaEntityBuilder.CreateScreenCaptureFromPath("Capturas/" + archivo).Build();
        var resultado = TestContext.CurrentContext.Result;
        if (resultado.Outcome.Status == TestStatus.Passed)
            test.Pass("Prueba exitosa", captura);
        else
            test.Fail("Falló: " + resultado.Message, captura);

        driver.Quit();
        driver.Dispose();
    }

    // ---------- Métodos de ayuda ----------
    void Paso(string texto) => test.Info(texto);
    void Pausa() => Thread.Sleep(400); // para que se vea bien en el video

    void Abrir(string pagina) =>
        driver.Navigate().GoToUrl(new Uri(Path.Combine(carpetaApp, pagina)).AbsoluteUri);

    void Escribir(string id, string texto)
    {
        var campo = driver.FindElement(By.Id(id));
        campo.Clear();
        campo.SendKeys(texto);
        Pausa();
    }

    void Clic(By by)
    {
        driver.FindElement(by).Click();
        Pausa();
    }

    void IniciarSesion(string usuario, string clave)
    {
        Abrir("login.html");
        Escribir("username", usuario);
        Escribir("password", clave);
        Clic(By.Id("login-btn"));
    }

    void Entrar()
    {
        Paso("Inicio de sesión con admin / 1234");
        IniciarSesion("admin", "1234");
        wait.Until(d => d.Url.EndsWith("index.html"));
    }

    void LlenarFormulario(string nombre, string precio, string stock)
    {
        Escribir("name", nombre);
        Escribir("price", precio);
        Escribir("stock", stock);
    }

    void Guardar() => Clic(By.Id("submit-btn"));

    void CrearProducto(string nombre, string precio, string stock)
    {
        Paso($"Crear producto {nombre} / {precio} / {stock}");
        LlenarFormulario(nombre, precio, stock);
        Guardar();
    }

    string RespuestaAlerta(bool aceptar = true)
    {
        var alerta = wait.Until(d =>
        {
            try { return d.SwitchTo().Alert(); }
            catch (NoAlertPresentException) { return null; }
        });
        string texto = alerta.Text;
        if (aceptar) alerta.Accept(); else alerta.Dismiss();
        Pausa();
        return texto;
    }

    int Productos() => driver.FindElements(By.CssSelector("#product-list .btn-edit")).Count;
    string Tabla() => driver.FindElement(By.Id("product-list")).Text;
    string ErrorLogin() => driver.FindElement(By.Id("login-error")).Text;
    string Valor(string id) => driver.FindElement(By.Id(id)).GetDomProperty("value");

    // =====================================================
    // HU-1: Inicio de sesión
    // =====================================================
    [Test]
    public void HU1_Login_CaminoFeliz()
    {
        Entrar();
        Assert.That(driver.Url, Does.Contain("index.html"));
        Assert.That(driver.FindElement(By.TagName("h1")).Text, Is.EqualTo("Inventario de Productos"));
    }

    [Test]
    public void HU1_Login_Negativa()
    {
        Paso("Login con contraseña incorrecta");
        IniciarSesion("admin", "incorrecta");
        Assert.That(ErrorLogin(), Is.EqualTo("Credenciales incorrectas."));
        Assert.That(driver.Url, Does.Contain("login.html"));

        Paso("Abrir el inventario sin sesión");
        Abrir("index.html");
        wait.Until(d => d.Url.EndsWith("login.html"));
        Assert.That(driver.Url, Does.Contain("login.html"));
    }

    [Test]
    public void HU1_Login_Limites()
    {
        Paso("Campos vacíos");
        Abrir("login.html");
        Clic(By.Id("login-btn"));
        Assert.That(ErrorLogin(), Is.EqualTo("Usuario y contraseña son obligatorios."));

        Paso("Usuario lleno y contraseña vacía");
        Escribir("username", "admin");
        Clic(By.Id("login-btn"));
        Assert.That(ErrorLogin(), Is.EqualTo("Usuario y contraseña son obligatorios."));
        Assert.That(driver.Url, Does.Contain("login.html"));
    }

    // =====================================================
    // HU-2: Crear producto
    // =====================================================
    [Test]
    public void HU2_Crear_CaminoFeliz()
    {
        Entrar();
        CrearProducto("Teclado", "3500", "10");
        Assert.That(Productos(), Is.EqualTo(1));
        Assert.That(Tabla(), Does.Contain("Teclado"));
        Assert.That(Tabla(), Does.Contain("RD$ 3500.00"));
        Assert.That(Valor("name"), Is.Empty);
    }

    [Test]
    public void HU2_Crear_Negativa()
    {
        Entrar();

        LlenarFormulario("", "3500", "10");
        Guardar();
        Assert.That(RespuestaAlerta(), Is.EqualTo("El nombre es obligatorio."));

        LlenarFormulario("Mouse", "0", "10");
        Guardar();
        Assert.That(RespuestaAlerta(), Is.EqualTo("El precio debe ser mayor a 0."));

        LlenarFormulario("Mouse", "-5", "10");
        Guardar();
        Assert.That(RespuestaAlerta(), Is.EqualTo("El precio debe ser mayor a 0."));

        Assert.That(Productos(), Is.EqualTo(0));
    }

    [Test]
    public void HU2_Crear_Limites()
    {
        Entrar();
        string nombre50 = new string('A', 50);

        Paso("Valores mínimos y máximos válidos");
        CrearProducto("A", "0.01", "0");
        CrearProducto(nombre50, "1000000", "10000");
        Assert.That(Productos(), Is.EqualTo(2));

        Paso("Valores justo fuera del límite");
        LlenarFormulario(new string('B', 51), "10", "1");
        Guardar();
        Assert.That(RespuestaAlerta(), Is.EqualTo("El nombre no puede superar 50 caracteres."));

        LlenarFormulario("X", "1000000.01", "1");
        Guardar();
        Assert.That(RespuestaAlerta(), Is.EqualTo("El precio no puede superar RD$ 1,000,000."));

        LlenarFormulario("X", "10", "10001");
        Guardar();
        Assert.That(RespuestaAlerta(), Is.EqualTo("La cantidad no puede superar 10,000."));

        LlenarFormulario("X", "10", "-1");
        Guardar();
        Assert.That(RespuestaAlerta(), Is.EqualTo("La cantidad debe ser 0 o mayor."));

        Assert.That(Productos(), Is.EqualTo(2));
    }

    // =====================================================
    // HU-3: Consultar productos
    // =====================================================
    [Test]
    public void HU3_Consultar_CaminoFeliz()
    {
        Entrar();
        CrearProducto("Monitor", "100.5", "4");
        CrearProducto("Laptop", "45000", "2");
        Assert.That(Productos(), Is.EqualTo(2));
        Assert.That(Tabla(), Does.Contain("RD$ 100.50"));

        Paso("Recargar la página");
        driver.Navigate().Refresh();
        wait.Until(d => d.FindElements(By.CssSelector("#product-list .btn-edit")).Count == 2);
        Assert.That(Productos(), Is.EqualTo(2));
        Assert.That(Tabla(), Does.Contain("Laptop"));
    }

    [Test]
    public void HU3_Consultar_Negativa()
    {
        Paso("Ver la tabla sin sesión");
        Abrir("index.html");
        wait.Until(d => d.Url.EndsWith("login.html"));
        Assert.That(driver.Url, Does.Contain("login.html"));

        Entrar();
        Assert.That(Tabla(), Does.Contain("No hay productos registrados todavía."));
        Assert.That(Productos(), Is.EqualTo(0));
    }

    [Test]
    public void HU3_Consultar_Limites()
    {
        Entrar();
        string nombre50 = new string('C', 50);
        CrearProducto("A", "0.01", "0");
        CrearProducto(nombre50, "1000000", "10000");

        Assert.That(Tabla(), Does.Contain("RD$ 0.01"));
        Assert.That(Tabla(), Does.Contain("RD$ 1000000.00"));
        Assert.That(Tabla(), Does.Contain(nombre50));
        Assert.That(Tabla(), Does.Contain("10000"));
    }

    // =====================================================
    // HU-4: Editar producto
    // =====================================================
    [Test]
    public void HU4_Editar_CaminoFeliz()
    {
        Entrar();
        CrearProducto("Teclado", "3500", "10");

        Clic(By.CssSelector(".btn-edit"));
        Assert.That(Valor("name"), Is.EqualTo("Teclado"));
        Assert.That(driver.FindElement(By.Id("submit-btn")).Text, Is.EqualTo("Actualizar Producto"));

        Escribir("price", "4000");
        Guardar();
        Assert.That(Productos(), Is.EqualTo(1));
        Assert.That(Tabla(), Does.Contain("RD$ 4000.00"));
        Assert.That(driver.FindElement(By.Id("submit-btn")).Text, Is.EqualTo("Guardar Producto"));
    }

    [Test]
    public void HU4_Editar_Negativa()
    {
        Entrar();
        CrearProducto("Teclado", "3500", "10");

        Clic(By.CssSelector(".btn-edit"));
        Escribir("price", "0");
        Guardar();
        Assert.That(RespuestaAlerta(), Is.EqualTo("El precio debe ser mayor a 0."));
        Assert.That(Tabla(), Does.Contain("RD$ 3500.00"));

        Paso("Cancelar la edición");
        Clic(By.Id("cancel-btn"));
        Assert.That(Tabla(), Does.Contain("RD$ 3500.00"));
        Assert.That(Valor("name"), Is.Empty);
    }

    [Test]
    public void HU4_Editar_Limites()
    {
        Entrar();
        CrearProducto("Teclado", "3500", "10");

        Paso("Actualizar con los valores máximos");
        Clic(By.CssSelector(".btn-edit"));
        Escribir("price", "1000000");
        Escribir("stock", "10000");
        Guardar();
        Assert.That(Tabla(), Does.Contain("RD$ 1000000.00"));
        Assert.That(Tabla(), Does.Contain("10000"));

        Paso("Intentar pasarse del precio máximo");
        Clic(By.CssSelector(".btn-edit"));
        Escribir("price", "1000000.01");
        Guardar();
        Assert.That(RespuestaAlerta(), Is.EqualTo("El precio no puede superar RD$ 1,000,000."));
        Assert.That(Tabla(), Does.Contain("RD$ 1000000.00"));

        Paso("Actualizar con los valores mínimos");
        Escribir("price", "0.01");
        Escribir("stock", "0");
        Guardar();
        Assert.That(Tabla(), Does.Contain("RD$ 0.01"));
    }

    // =====================================================
    // HU-5: Eliminar producto
    // =====================================================
    [Test]
    public void HU5_Eliminar_CaminoFeliz()
    {
        Entrar();
        CrearProducto("Teclado", "3500", "10");

        Clic(By.CssSelector(".btn-delete"));
        Assert.That(RespuestaAlerta(true), Is.EqualTo("¿Estás seguro de que deseas eliminar este producto?"));
        Assert.That(Productos(), Is.EqualTo(0));
        Assert.That(Tabla(), Does.Contain("No hay productos registrados todavía."));
    }

    [Test]
    public void HU5_Eliminar_Negativa()
    {
        Entrar();
        CrearProducto("Teclado", "3500", "10");

        Paso("Cancelar la confirmación de eliminación");
        Clic(By.CssSelector(".btn-delete"));
        RespuestaAlerta(false);
        Assert.That(Productos(), Is.EqualTo(1));
        Assert.That(Tabla(), Does.Contain("Teclado"));
    }

    [Test]
    public void HU5_Eliminar_Limites()
    {
        Entrar();
        CrearProducto("Primero", "100", "1");
        CrearProducto("Segundo", "200", "2");

        Paso("Eliminar uno de dos productos");
        Clic(By.CssSelector(".btn-delete"));
        RespuestaAlerta(true);
        Assert.That(Productos(), Is.EqualTo(1));
        Assert.That(Tabla(), Does.Contain("Segundo"));
        Assert.That(Tabla(), Does.Not.Contain("Primero"));

        Paso("Eliminar el último producto");
        Clic(By.CssSelector(".btn-delete"));
        RespuestaAlerta(true);
        Assert.That(Productos(), Is.EqualTo(0));
        Assert.That(Tabla(), Does.Contain("No hay productos registrados todavía."));
    }
}