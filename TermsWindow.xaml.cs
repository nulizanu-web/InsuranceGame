using System.Windows;
using System.Windows.Controls;
using InsuranceGame.Models;

namespace InsuranceGame;

// окно, в котором менеджер задаёт новые условия страховки
public partial class TermsWindow : Window
{
    private readonly InsuranceProduct _product;

    // выбранные условия (если окно закрыто крестиком — остаются прежние)
    public InsuranceTerms Result { get; private set; }

    public TermsWindow(InsuranceProduct product, int month)
    {
        InitializeComponent();
        _product = product;
        Result = product.Terms.Clone();

        tbTitle.Text = $"Срок условий истёк: {product.Name}";
        tbInfo.Text = $"Месяц {month}. Базовый спрос: {product.BaseDemand}. " +
                      "Введите новые значения или оставьте прежние.";

        var t = product.Terms;
        tbPremium.Text = InputHelper.Str(t.Premium);
        tbDuration.Text = t.DurationMonths.ToString();
        tbMaxPayout.Text = InputHelper.Str(t.MaxPayout);
        tbDeductible.Text = InputHelper.Str(t.Deductible);
        tbValid.Text = t.ValidMonths.ToString();

        foreach (var tb in new[] { tbPremium, tbDuration, tbMaxPayout, tbDeductible, tbValid })
            tb.TextChanged += (s, e) => UpdateDemand();

        UpdateDemand();
    }

    // читаем и проверяем поля (границы как в консольной версии)
    private bool TryRead(out InsuranceTerms terms, out string error)
    {
        terms = null;
        error = null;

        if (!InputHelper.TryDouble(tbPremium.Text, 1, 100000, out double premium))
            error = "Месячный взнос — число от 1 до 100 000.";
        else if (!InputHelper.TryInt(tbDuration.Text, 1, 36, out int duration))
            error = "Срок договора — целое число от 1 до 36.";
        else if (!InputHelper.TryDouble(tbMaxPayout.Text, 1, 10000000, out double maxPayout))
            error = "Макс. сумма возмещения — число от 1 до 10 000 000.";
        else if (!InputHelper.TryDouble(tbDeductible.Text, 0, maxPayout, out double deductible))
            error = "Франшиза — число от 0 до максимальной суммы возмещения.";
        else if (!InputHelper.TryInt(tbValid.Text, 1, 24, out int valid))
            error = "Срок действия условий — целое число от 1 до 24.";
        else
            terms = new InsuranceTerms
            {
                Premium = premium,
                DurationMonths = duration,
                MaxPayout = maxPayout,
                Deductible = deductible,
                ValidMonths = valid
            };

        return error == null;
    }

    // пересчёт ожидаемого спроса при изменении условий
    private void UpdateDemand()
    {
        if (_product == null) return;

        if (TryRead(out var t, out _))
        {
            double d = _product.DemandStrategy.CalculateDemand(_product.BaseDemand, t);
            tbDemand.Text = $"Новый ожидаемый спрос: {d:F1} покупателей в месяц";
        }
        else
        {
            tbDemand.Text = "Новый ожидаемый спрос: —";
        }
    }

    private void btnApply_Click(object sender, RoutedEventArgs e)
    {
        if (!TryRead(out var t, out string error))
        {
            tbError.Text = error;
            return;
        }
        Result = t;
        DialogResult = true;
    }

    private void btnKeep_Click(object sender, RoutedEventArgs e)
    {
        Result = _product.Terms.Clone();
        DialogResult = false;
    }
}
