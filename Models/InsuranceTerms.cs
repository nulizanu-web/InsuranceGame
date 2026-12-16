namespace InsuranceGame.Models;

//условия страховки
public class InsuranceTerms
{
    public double Premium { get; set; }        // ежемесячный взнос, у.е.
    public int DurationMonths { get; set; }    // срок действия договора, мес.
    public double MaxPayout { get; set; }      // максимальная сумма возмещения
    public double Deductible { get; set; }     // франшиза: выплата только если ущерб >= франшизы
    public int ValidMonths { get; set; }       // на сколько месяцев установлены эти условия

    // общая стоимость страховки
    public double TotalCost => Premium * DurationMonths;

    public InsuranceTerms Clone() 
    {
        return (InsuranceTerms)MemberwiseClone();
    }
}
