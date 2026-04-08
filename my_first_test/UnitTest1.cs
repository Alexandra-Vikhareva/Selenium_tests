using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace my_first_test;

public class Tests
{
    private IWebDriver driver;
    private WebDriverWait wait;

    [SetUp]
    public void Setup()
    {
        var options = new ChromeOptions();
        options.AddArguments("--start-maximized", "--disable-extensions", "--no-sandbox");

        driver = new ChromeDriver();
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    [TearDown]
    public void TearDown()
    {
        driver.Quit();
        driver.Dispose();
    }

    private void Authorize()
    {

        driver.Navigate().GoToUrl("https://staff-testing.testkontur.ru/");

        var login = driver.FindElement(By.Id("Username"));
        var password = driver.FindElement(By.Id("Password"));
        var loginButton = driver.FindElement(By.ClassName("form-button"));

        login.SendKeys("vihsacha@yandex.ru");
        password.SendKeys("!3LoLuAce3!");
        loginButton.Click();

        wait.Until(d => d.FindElement(By.CssSelector("[data-tid='Title']")).Displayed);
    }

    [Test]
    [Description("Проверяет успешный вход в систему")]
    public void Authorization_test()
    {
        Authorize();

        Assert.That(driver.Title, Does.Contain("Новости"), "При попытке авторизации не произошел переход на страницу 'Новости', заголовок страницы не содержит 'Новости'");
    }

    [Test]
    [Description("Переход в раздел 'Сообщества' через меню")]
    public void Navigation_menu_element_test()
    {
        Authorize();
        
        wait.Until(d => d.Url == "https://staff-testing.testkontur.ru/news");

        var menuButton = driver.FindElement(By.CssSelector("[data-tid='SidebarMenuButton']"));
        menuButton.Click();

        wait.Until(d => d.FindElement(By.CssSelector("[data-tid='SidePage__root']")).Displayed);

        var community = driver.FindElements(By.CssSelector("[data-tid='Community']"))[1];
        community.Click();

        wait.Until(d => d.Url == "https://staff-testing.testkontur.ru/communities");
        var titlePageElement = driver.FindElement(By.CssSelector("[data-tid='Title']"));

        Assert.That(titlePageElement.Text, Is.EqualTo("Сообщества"), "При переходе на страницу 'Сообщества' через меню заголовок страницы не 'Сообщества'");
    }

    [Test]
    [Description("Поиск сотрудника по ФИО и проверка наличия результата")]
    public void Search_test()
    {
        Authorize();
        wait.Until(d => d.FindElement(By.CssSelector("[data-tid='Title']")).Displayed);

        var search = driver.FindElement(By.CssSelector("[data-tid='SearchBar']"));
        search.Click();

        var searchInput = driver.FindElement(By.CssSelector("[placeholder='Поиск сотрудника, подразделения, сообщества, мероприятия']"));
        searchInput.SendKeys("Вихарева Александра Денисовна");

        var resultsContainer = wait.Until(d => d.FindElement(By.CssSelector("[data-tid='ScrollContainer__inner']")));
    
        // Ищем кнопку, внутри которой есть div с нужным title
        var resultItem = wait.Until(d => 
            resultsContainer.FindElement(By.XPath($".//button[@data-tid='ComboBoxMenu__item'][.//div[@title='Вихарева Александра Денисовна']]"))
        );
        
        // Проверяем, что элемент отображается (или его текст)
        Assert.That(resultItem.Displayed, Is.True, 
            "В результатах поиска не найден сотрудник 'Вихарева Александра Денисовна'");
    }

    [Test]
    [Description("Выход из системы через меню пользователя")]
    public void Logout_from_userMenu_test()
    {
        Authorize();

        var userMenu = wait.Until(d => d.FindElement(By.CssSelector("[data-tid='ProfileMenu']")));
        userMenu.Click();

        var logoutButton = wait.Until(d => d.FindElement(By.CssSelector("[data-tid='Logout']")));
        logoutButton.Click();

        wait.Until(d => d.Url.Contains("/Account/Logout"));

        var head3PageElement = driver.FindElement(By.TagName("h3"));

        Assert.That(head3PageElement.Text, Is.EqualTo("Вы вышли из учетной записи"), "При выходе из системы через меню пользователя, не отображается сообщение 'Вы вышли из учетной записи'.");
    }

    [Test]
    [Description("Добавление комментария к новости")]
    public void Add_comment_to_news_test()
    {
        Authorize();

        wait.Until(d => d.FindElement(By.CssSelector("[data-tid='PageHeader']")).Displayed);

        var addComment = driver.FindElement(By.CssSelector("[data-tid='AddComment']"));
        addComment.Click();

        var commentInput = wait.Until(d => d.FindElement(By.CssSelector("[data-tid='CommentInput']")));

        string commentText = $"Автотест {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
        commentInput.SendKeys(commentText);
        
        var submitButton = wait.Until(d => d.FindElement(By.XPath("//button[contains(., 'Отправить')]")));
        submitButton.Click();

        var commentElement = wait.Until(d => d.FindElement(By.XPath($"//*[@data-tid='TextComment'][contains(text(), '{commentText}')]")));
    
        Assert.That(commentElement.Text, Is.EqualTo(commentText), $"Текст комментария не совпадает. Ожидалось: '{commentText}', Фактически: '{commentElement.Text}'");
    }
}