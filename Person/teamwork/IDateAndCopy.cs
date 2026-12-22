namespace teamwork;

public interface IDateAndCopy
{
    object DeepСopy();
    DateTime Date {  get; set; }
}