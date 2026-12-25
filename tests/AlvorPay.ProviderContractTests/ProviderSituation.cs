namespace AlvorPay.ProviderContractTests;

public enum ProviderSituation
{
    Collects,

    /// <summary>Confirms that no money moved.</summary>
    Refuses,

    /// <summary>Collects the money, but the answer never arrives.</summary>
    LosesTheAnswer,

    /// <summary>Gives an answer that its documentation does not explain.</summary>
    AnswersUnclearly,
}
