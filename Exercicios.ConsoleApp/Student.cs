namespace Exercicios.ConsoleApp;

public class Student
{
    public List<Test> Tests = [];
    public void AddTest(Test test)
    {
        Tests.Add(test);
    }
    public decimal HarmonicAverage() => Tests.Count / Tests.Sum(t => 1m / t.Score);
    public decimal WeightedAverage() => Tests.Sum(t => t.Score * t.Weight) / Tests.Sum(t => t.Weight);
}
public class Test
{
    public decimal Score;
    public decimal Weight = 1;
}