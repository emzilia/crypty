namespace crypty.tests;

public class ProcessArgsTests
{
    [Fact] // ProcessArgs.Run should return a 1 if the file is invalid
    public void ProcessArgs_EndIfInvalidFile()
    {
		var dummyOperand = "-e";
		var fakeFileName = "ObviouslyNotARealFile";

		var result = ProcessArgs.Run(new string[] {dummyOperand, fakeFileName});

		Assert.Equal(1, result);
    }
}
