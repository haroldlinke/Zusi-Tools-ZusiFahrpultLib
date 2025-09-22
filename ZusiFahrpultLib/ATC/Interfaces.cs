namespace ZusiFahrpultLib.ATC
{
  public interface IAtc
  {
    string Bauart { get; }
    IUpdateable Settings { get; }
    IUpdateable RunningData { get; }
    IUpdateable ZUBSettings { get; }
    IUpdateable ZUBRunningData { get; }
    //IUpdateable ETCSSettings { get; }
    //IUpdateable ETCSRunningData { get; }
  }
}