using OpenQA.Selenium;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Page Object cho bước 1 thanh toán — nhập thông tin khách hàng (/checkout-step-one.html).
/// </summary>
public class CheckoutStepOnePage : BasePage
{
    private readonly By _firstNameInput = By.CssSelector("[data-test='firstName']");
    private readonly By _lastNameInput = By.CssSelector("[data-test='lastName']");
    private readonly By _postalCodeInput = By.CssSelector("[data-test='postalCode']");
    private readonly By _continueButton = By.CssSelector("[data-test='continue']");
    private readonly By _cancelButton = By.CssSelector("[data-test='cancel']");
    private readonly By _errorBanner = By.CssSelector("[data-test='error']");

    public CheckoutStepOnePage(IWebDriver driver, int timeoutSeconds = 10, int stepDelayMs = 0, int typeCharDelayMs = 0)
        : base(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs) { }

    public void WaitUntilLoaded()
    {
        WaitUrlContains("checkout-step-one.html");
        WaitVisible(_firstNameInput);
    }

    public void FillCustomerInfo(string firstName, string lastName, string postalCode)
    {
        Type(_firstNameInput, firstName);
        Type(_lastNameInput, lastName);
        Type(_postalCodeInput, postalCode);
    }

    public void ClickContinue() => Click(_continueButton);

    public void SubmitCustomerInfo(string firstName, string lastName, string postalCode)
    {
        FillCustomerInfo(firstName, lastName, postalCode);
        ClickContinue();
    }

    public void ClickCancel() => Click(_cancelButton);

    public string GetErrorMessage() => GetText(_errorBanner);
}
