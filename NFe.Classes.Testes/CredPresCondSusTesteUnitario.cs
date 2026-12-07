using System;
using System.IO;
using System.Xml.Serialization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFe.Classes.Informacoes.Detalhe.Tributacao.Compartilhado.InformacoesIbsCbs.InformacoesCbs;
using NFe.Classes.Informacoes.Detalhe.Tributacao.Compartilhado.InformacoesIbsCbs.InformacoesIbs;

namespace NFe.Classes.Testes;

/// <summary>
///     TCredPres (gIBSCredPres/gCBSCredPres) tem choice entre vCredPres e vCredPresCondSus. A escolha segue
///     vCredPresCondSusSpecified: sem atribuição, a regra anterior (valor diferente de zero); atribuída, vale mesmo
///     para o valor zero, e a leitura do XML a restaura.
/// </summary>
[TestClass]
public class CredPresCondSusTesteUnitario
{
    private static string Serializar<T>(T grupo)
    {
        using var writer = new StringWriter();
        new XmlSerializer(typeof(T)).Serialize(writer, grupo);
        return writer.ToString();
    }

    private static T Ler<T>(string xml)
    {
        using var reader = new StringReader(xml);
        return (T)new XmlSerializer(typeof(T)).Deserialize(reader)!;
    }

    private static void AssertSoVCredPres(string xml)
    {
        StringAssert.Contains(xml, "<vCredPres>");
        Assert.IsFalse(xml.Contains("<vCredPresCondSus>"), xml);
    }

    private static void AssertSoCondSus(string xml)
    {
        StringAssert.Contains(xml, "<vCredPresCondSus>");
        Assert.IsFalse(xml.Contains("<vCredPres>"), xml);
    }

    [TestMethod(displayName: "Sem indicação explícita, vCredPresCondSus zerado emite vCredPres (regra anterior).")]
    public void SemIndicacao_CondSusZero_EmiteVCredPres()
    {
        AssertSoVCredPres(Serializar(new gIBSCredPres { pCredPres = 1m, vCredPres = 5m, vCredPresCondSus = 0m }));
        AssertSoVCredPres(Serializar(new gCBSCredPres { pCredPres = 1m, vCredPres = 5m, vCredPresCondSus = 0m }));
    }

    [TestMethod(displayName: "Sem indicação explícita, vCredPresCondSus diferente de zero emite só vCredPresCondSus (regra anterior).")]
    public void SemIndicacao_CondSusPreenchido_EmiteCondSus()
    {
        AssertSoCondSus(Serializar(new gIBSCredPres { pCredPres = 1m, vCredPresCondSus = 3m }));
        AssertSoCondSus(Serializar(new gCBSCredPres { pCredPres = 1m, vCredPresCondSus = 3m }));
    }

    [TestMethod(displayName: "Com vCredPresCondSusSpecified = true, o zero sai como vCredPresCondSus e a ida e volta preserva a escolha.")]
    public void CondSusZeroIndicado_EmiteCondSusEPreservaNaLeitura()
    {
        var xmlIbs = Serializar(new gIBSCredPres { pCredPres = 1m, vCredPresCondSus = 0m, vCredPresCondSusSpecified = true });
        var xmlCbs = Serializar(new gCBSCredPres { pCredPres = 1m, vCredPresCondSus = 0m, vCredPresCondSusSpecified = true });
        AssertSoCondSus(xmlIbs);
        AssertSoCondSus(xmlCbs);

        var ibs = Ler<gIBSCredPres>(xmlIbs);
        var cbs = Ler<gCBSCredPres>(xmlCbs);
        Assert.IsTrue(ibs.vCredPresCondSusSpecified, "a leitura do XML marca a condição suspensiva");
        Assert.IsTrue(cbs.vCredPresCondSusSpecified, "a leitura do XML marca a condição suspensiva");
        AssertSoCondSus(Serializar(ibs));
        AssertSoCondSus(Serializar(cbs));
    }

    [TestMethod(displayName: "XML com vCredPres zerado é lido sem condição suspensiva e reemitido com vCredPres.")]
    public void LeituraDeVCredPresZero_ReemiteVCredPres()
    {
        var ibs = Ler<gIBSCredPres>(Serializar(new gIBSCredPres { pCredPres = 1m, vCredPres = 0m }));

        Assert.IsFalse(ibs.vCredPresCondSusSpecified);
        AssertSoVCredPres(Serializar(ibs));
    }

    [TestMethod(displayName: "Com vCredPresCondSusSpecified = false, emite vCredPres mesmo com vCredPresCondSus preenchido.")]
    public void CondSusDesligadoExplicitamente_EmiteVCredPres()
    {
        AssertSoVCredPres(Serializar(new gCBSCredPres { pCredPres = 1m, vCredPres = 2m, vCredPresCondSus = 3m, vCredPresCondSusSpecified = false }));
    }
}
