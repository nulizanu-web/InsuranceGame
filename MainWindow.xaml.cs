using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using InsuranceGame.Models;
using InsuranceGame.Observers;
using InsuranceGame.Simulation;

namespace InsuranceGame;

// данные для карточки страховки слева
public class ProductCardView
{
    public string Name { get; set; }
    public string TermsText { get; set; }
    public string DemandText { get; set; }
    public string ValidText { get; set; }
}

public partial class MainWindow : Window
{
    private Game _game;
    private readonly ObservableCollection<MonthResult> _history = new ObservableCollection<MonthResult>();
    private readonly ObservableCollection<ProductMonthInfo> _lastMonth = new ObservableCollection<ProductMonthInfo>();

    private static readonly Brush AccentBrush = new SolidColorBrush(Color.FromRgb(0x2F, 0x6F, 0xED));
    private static readonly Brush GridBrush = new SolidColorBrush(Color.FromRgb(0xE3, 0xE8, 0xF0));
    private static readonly Brush MutedBrush = new SolidColorBrush(Color.FromRgb(0x6B, 0x76, 0x86));
    private static readonly Brush RedBrush = new SolidColorBrush(Color.FromRgb(0xC6, 0x28, 0x28));
    private static readonly Brush GreenBrush = new SolidColorBrush(Color.FromRgb(0x2E, 0x7D, 0x32));

    public MainWindow()
    {
        InitializeComponent();
        dgHistory.ItemsSource = _history;
        dgLastMonth.ItemsSource = _lastMonth;
        LoadDefaults();
    }

    // ---------------------------------------------------------------- настройки

    private void LoadDefaults()
    {
        var par = new SimulationParameters();
        var inv = CultureInfo.InvariantCulture;

        tbMonths.Text = par.Months.ToString(inv);
        tbCapital.Text = InputHelper.Str(par.StartCapital);
        tbTax.Text = InputHelper.Str(par.TaxPercent);
        tbMinClaims.Text = par.MinClaims.ToString(inv);
        tbMaxClaims.Text = par.MaxClaims.ToString(inv);
        tbRandom.Text = par.MaxRandomBuyers.ToString(inv);
        tbSeed.Text = par.Seed.ToString(inv);
        cbDemand.SelectedIndex = par.UseSensitiveDemand ? 1 : 0;
        cbMode.SelectedIndex = par.ManagerIsManual ? 0 : 1;

        // базовый спрос по умолчанию берём из фабрик страховок
        var tmp = new Game(par);
        tbDemandHome.Text = tmp.Company.Products[0].BaseDemand.ToString(inv);
        tbDemandCar.Text = tmp.Company.Products[1].BaseDemand.ToString(inv);
        tbDemandHealth.Text = tmp.Company.Products[2].BaseDemand.ToString(inv);

        tbSettingsError.Text = "";
    }

    // пояснения к выбранной модели спроса и режиму
    private void cbDemand_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (tbDemandHelp == null) return;
        tbDemandHelp.Text = cbDemand.SelectedIndex == 1
            ? "Спрос = базовый спрос × коэффициент, где коэффициент = 2 − 2 × (стоимость договора ÷ макс. возмещение), " +
              "не меньше 0 и не больше 3. Реагирует на цену сильнее: дешёвая страховка привлекает намного больше покупателей, " +
              "а если стоимость договора не меньше макс. возмещения — страховку не покупают вообще."
            : "Спрос = базовый спрос × коэффициент, где коэффициент = 1,5 − (стоимость договора ÷ макс. возмещение), " +
              "не меньше 0,1 и не больше 2. Чем дешевле страховка относительно возможной выплаты, тем больше покупателей; " +
              "спрос меняется плавно, даже невыгодную страховку кто-то покупает. Стоимость договора = месячный взнос × срок договора.";
    }

    private void cbMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (tbModeHelp == null) return;
        tbModeHelp.Text = cbMode.SelectedIndex == 1
            ? "Условия страховок остаются такими, как заданы по умолчанию, и игра проходит сама, без твоего участия. " +
              "Нужно для сравнения: насколько ручные решения лучше, чем «ничего не менять»."
            : "Когда у страховки истекает срок действия условий (по умолчанию через 6 месяцев), открывается окно, " +
              "где ты сам меняешь взнос, срок договора, макс. возмещение и франшизу. Основной режим игры: ты — менеджер компании.";
    }

    private void btnDefaults_Click(object sender, RoutedEventArgs e) => LoadDefaults();

    private void btnStart_Click(object sender, RoutedEventArgs e)
    {
        string err = null;
        int months = 0, minClaims = 0, maxClaims = 0, random = 0, seed = 0, d0 = 0, d1 = 0, d2 = 0;
        double capital = 0, tax = 0;

        if (!InputHelper.TryInt(tbMonths.Text, 6, 24, out months))
            err = "Число месяцев — целое число от 6 до 24.";
        else if (!InputHelper.TryDouble(tbCapital.Text, 1, 100000000, out capital))
            err = "Начальный капитал — число от 1 до 100 000 000.";
        else if (!InputHelper.TryDouble(tbTax.Text, 0, 100, out tax))
            err = "Налог — число от 0 до 100 (%).";
        else if (!InputHelper.TryInt(tbMinClaims.Text, 0, 1000, out minClaims))
            err = "Мин. число страховых случаев — целое число от 0 до 1000.";
        else if (!InputHelper.TryInt(tbMaxClaims.Text, minClaims, 1000, out maxClaims))
            err = $"Макс. число страховых случаев — целое число от {minClaims} до 1000.";
        else if (!InputHelper.TryInt(tbRandom.Text, 0, 1000, out random))
            err = "Случайная добавка — целое число от 0 до 1000.";
        else if (!InputHelper.TryInt(tbSeed.Text, 0, 1000000, out seed))
            err = "Seed — целое число от 0 до 1 000 000.";
        else if (!InputHelper.TryInt(tbDemandHome.Text, 0, 10000, out d0))
            err = "Базовый спрос (жильё) — целое число от 0 до 10 000.";
        else if (!InputHelper.TryInt(tbDemandCar.Text, 0, 10000, out d1))
            err = "Базовый спрос (автомобиль) — целое число от 0 до 10 000.";
        else if (!InputHelper.TryInt(tbDemandHealth.Text, 0, 10000, out d2))
            err = "Базовый спрос (здоровье) — целое число от 0 до 10 000.";

        if (err != null)
        {
            tbSettingsError.Text = err;
            return;
        }
        tbSettingsError.Text = "";

        var par = new SimulationParameters
        {
            Months = months,
            StartCapital = capital,
            TaxPercent = tax,
            MinClaims = minClaims,
            MaxClaims = maxClaims,
            MaxRandomBuyers = random,
            Seed = seed,
            UseSensitiveDemand = cbDemand.SelectedIndex == 1,
            ManagerIsManual = cbMode.SelectedIndex == 0
        };

        _game = new Game(par);
        _game.SetBaseDemand(0, d0);
        _game.SetBaseDemand(1, d1);
        _game.SetBaseDemand(2, d2);

        // подписываем наблюдателя на события компании (паттерн Наблюдатель)
        _game.Company.Attach(new BankruptcyMessageObserver(msg =>
            MessageBox.Show(msg, "Банкротство", MessageBoxButton.OK, MessageBoxImage.Warning)));

        _history.Clear();
        _lastMonth.Clear();
        bdSummary.Visibility = Visibility.Collapsed;
        btnNext.IsEnabled = true;
        btnRunAll.IsEnabled = true;

        tbTaxInfo.Text = $"{par.TaxPercent:0.##}%";
        tbModelInfo.Text = $"{(par.UseSensitiveDemand ? "Чувствительный к цене спрос" : "Стандартный спрос")}\n" +
                           $"{(par.ManagerIsManual ? "Менеджер вручную" : "Условия не меняются (авто)")}";

        RefreshAll();

        SettingsView.Visibility = Visibility.Collapsed;
        GameView.Visibility = Visibility.Visible;
    }

    // ---------------------------------------------------------------- ход игры

    private void btnNext_Click(object sender, RoutedEventArgs e) => StepMonth();

    private void btnRunAll_Click(object sender, RoutedEventArgs e)
    {
        while (_game != null && !_game.IsFinished)
            StepMonth();
    }

    private void StepMonth()
    {
        if (_game == null || _game.IsFinished) return;

        var result = _game.PlayMonth();                 // налог, продажи, выплаты
        _history.Add(result);
        _lastMonth.Clear();
        foreach (var p in result.Products) _lastMonth.Add(p);

        if (!_game.IsFinished)
            ReviewTerms();                              // менеджер меняет условия (если пора)

        RefreshAll();
        if (_game.IsFinished) ShowSummary();
    }

    // менеджер меняет условия тех страховок, у которых срок действия условий истёк
    private void ReviewTerms()
    {
        foreach (var p in _game.GetProductsToReview())
        {
            var dlg = new TermsWindow(p, _game.CurrentMonth) { Owner = this };
            dlg.ShowDialog();
            _game.ApplyTerms(p, dlg.Result);
        }
    }

    private void ShowSummary()
    {
        var c = _game.Company;
        bool bankrupt = c.IsBankrupt;

        tbSummary.Text =
            "ИТОГ ИГРЫ\n" +
            $"Начальный капитал: {_game.Parameters.StartCapital:N0}\n" +
            $"Конечный капитал: {c.Capital:N0}\n" +
            (bankrupt
                ? "Результат: БАНКРОТСТВО — не хватило денег на страховые выплаты."
                : "Результат: компания работает.");

        bdSummary.Background = new SolidColorBrush(bankrupt
            ? Color.FromRgb(0xFD, 0xEC, 0xEA)
            : Color.FromRgb(0xE8, 0xF5, 0xE9));
        bdSummary.Visibility = Visibility.Visible;

        btnNext.IsEnabled = false;
        btnRunAll.IsEnabled = false;
    }

    private void btnNew_Click(object sender, RoutedEventArgs e)
    {
        if (_game != null && !_game.IsFinished)
        {
            var answer = MessageBox.Show("Текущая игра не закончена. Начать новую?", "Новая игра",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes) return;
        }

        GameView.Visibility = Visibility.Collapsed;
        SettingsView.Visibility = Visibility.Visible;
        _game = null;
    }

    // ---------------------------------------------------------------- отображение

    private void RefreshAll()
    {
        if (_game == null) return;

        tbMonth.Text = $"{_game.CurrentMonth} из {_game.Parameters.Months}";
        tbCapitalNow.Text = _game.Company.Capital.ToString("N0");
        tbCapitalNow.Foreground = _game.Company.Capital < 0 ? RedBrush : GreenBrush;

        RefreshProducts();
        DrawChart();

        if (_history.Count > 0)
            dgHistory.ScrollIntoView(_history[_history.Count - 1]);
    }

    private void RefreshProducts()
    {
        var list = new List<ProductCardView>();
        foreach (var p in _game.Company.Products)
        {
            var t = p.Terms;
            string valid;
            if (!_game.Parameters.ManagerIsManual)
                valid = "Условия не меняются (авто-режим).";
            else if (p.TermsExpireMonth > _game.CurrentMonth)
                valid = $"Условия действуют по {p.TermsExpireMonth}-й месяц включительно.";
            else
                valid = "Срок условий истёк.";

            list.Add(new ProductCardView
            {
                Name = p.Name,
                TermsText =
                    $"Месячный взнос: {t.Premium:0.##}\n" +
                    $"Срок договора: {t.DurationMonths} мес.\n" +
                    $"Стоимость договора: {t.TotalCost:0.##}\n" +
                    $"Макс. возмещение: {t.MaxPayout:0.##}\n" +
                    $"Франшиза: {t.Deductible:0.##}",
                DemandText = $"Спрос: базовый {p.BaseDemand}, ожидаемый {p.CurrentDemand:F1}",
                ValidText = valid
            });
        }
        icProducts.ItemsSource = list;
    }

    private void cvChart_SizeChanged(object sender, SizeChangedEventArgs e) => DrawChart();

    // график капитала (рисуем на Canvas)
    private void DrawChart()
    {
        cvChart.Children.Clear();
        if (_game == null) return;

        double w = cvChart.ActualWidth, h = cvChart.ActualHeight;
        if (w < 120 || h < 80) return;

        var data = _game.CapitalHistory;
        int months = _game.Parameters.Months;

        const double left = 72, right = 16, top = 10, bottom = 26;
        double pw = w - left - right, ph = h - top - bottom;

        double min = Math.Min(0, data.Min());
        double max = Math.Max(data.Max(), 1);
        double pad = (max - min) * 0.05;
        max += pad;
        if (min < 0) min -= pad;
        double range = max - min;

        double X(int i) => left + pw * i / months;
        double Y(double v) => top + ph * (max - v) / range;

        // горизонтальные линии и подписи по оси Y
        for (int k = 0; k <= 4; k++)
        {
            double val = min + range * k / 4;
            double y = Y(val);
            cvChart.Children.Add(new Line { X1 = left, X2 = left + pw, Y1 = y, Y2 = y, Stroke = GridBrush, StrokeThickness = 1 });

            var lbl = new TextBlock
            {
                Text = val.ToString("N0"),
                Width = left - 8,
                TextAlignment = TextAlignment.Right,
                Foreground = MutedBrush,
                FontSize = 11
            };
            Canvas.SetLeft(lbl, 0);
            Canvas.SetTop(lbl, y - 8);
            cvChart.Children.Add(lbl);
        }

        // нулевая линия, если капитал уходил ниже нуля
        if (min < 0)
        {
            double y0 = Y(0);
            cvChart.Children.Add(new Line
            {
                X1 = left, X2 = left + pw, Y1 = y0, Y2 = y0,
                Stroke = RedBrush, StrokeThickness = 1, StrokeDashArray = new DoubleCollection { 4, 3 }
            });
        }

        // подписи по оси X (месяцы)
        int step = months > 12 ? 2 : 1;
        for (int i = 0; i <= months; i += step)
        {
            var lbl = new TextBlock { Text = i.ToString(), Foreground = MutedBrush, FontSize = 11 };
            Canvas.SetLeft(lbl, X(i) - 4);
            Canvas.SetTop(lbl, top + ph + 5);
            cvChart.Children.Add(lbl);
        }

        // линия капитала
        var line = new Polyline { Stroke = AccentBrush, StrokeThickness = 2.5, StrokeLineJoin = PenLineJoin.Round };
        for (int i = 0; i < data.Count; i++)
            line.Points.Add(new Point(X(i), Y(data[i])));
        cvChart.Children.Add(line);

        // точки
        for (int i = 0; i < data.Count; i++)
        {
            var dot = new Ellipse
            {
                Width = 7, Height = 7,
                Fill = data[i] < 0 ? RedBrush : AccentBrush,
                ToolTip = $"Месяц {i}: {data[i]:N0}"
            };
            Canvas.SetLeft(dot, X(i) - 3.5);
            Canvas.SetTop(dot, Y(data[i]) - 3.5);
            cvChart.Children.Add(dot);
        }
    }
}
