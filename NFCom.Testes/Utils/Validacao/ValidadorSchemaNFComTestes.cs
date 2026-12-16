/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/

using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFCom.Testes.Comum;
using NFCom.Utils.Extensoes;
using NFCom.Utils.Validacao;

namespace NFCom.Testes.Utils.Validacao;

/// <summary>
/// Testes de <see cref="ValidadorSchemaNFCom"/>: NFCom válida, tag obrigatória ausente, namespace e raiz
/// desconhecidos, bloqueio de DTD/XXE, validação do detEvento pelo schema do evento e schemas de uma pasta.
/// </summary>
[TestClass]
public class ValidadorSchemaNFComTestes
{
    private static string XmlNFComAssinada()
    {
        return NFComDadosTeste.Preparar(NFComDadosTeste.Base()).ObterXmlString();
    }

    [TestMethod("Dada uma NFCom assinada e completa, quando validada com os schemas embutidos, então não há erros")]
    public void DadaNFComAssinadaQuandoValidadaEntaoNaoHaErros()
    {
        // Arrange
        var xml = XmlNFComAssinada();

        // Act
        var erros = SchemasTeste.Validador.Validar(xml);

        // Assert
        Assert.AreEqual(0, erros.Count, string.Join(" | ", erros));
    }

    [TestMethod("Dada uma NFCom sem uma tag obrigatória, quando validada, então devolve erro que cita a tag")]
    public void DadaNFComSemTagObrigatoriaQuandoValidadaEntaoErroCitaTag()
    {
        // Arrange
        var xml = XmlNFComAssinada();
        var semVerProc = xml.Replace("<verProc>Teste 1.0</verProc>", string.Empty);
        Assert.AreNotEqual(xml, semVerProc);

        // Act
        var erros = SchemasTeste.Validador.Validar(semVerProc);

        // Assert
        Assert.IsTrue(erros.Count > 0);
        Assert.IsTrue(erros.Any(e => e.Contains("verProc")), string.Join(" | ", erros));
        Assert.IsTrue(erros.All(e => e.Contains("linha")), "As mensagens devem indicar linha e coluna.");
    }

    [TestMethod("Dada uma NFCom inválida, quando chamado ValidarOuLancar, então lança ValidacaoSchemaNFComException com os erros")]
    public void DadaNFComInvalidaQuandoValidarOuLancarEntaoLancaComErros()
    {
        // Arrange
        var xml = XmlNFComAssinada().Replace("<verProc>Teste 1.0</verProc>", string.Empty);

        // Act
        var excecao = Assert.ThrowsException<ValidacaoSchemaNFComException>(() => SchemasTeste.Validador.ValidarOuLancar(xml));

        // Assert
        Assert.IsTrue(excecao.Erros.Count > 0);
        StringAssert.Contains(excecao.Message, "verProc");
    }

    [TestMethod("Dada uma NFCom válida, quando chamado ValidarOuLancar, então não lança")]
    public void DadaNFComValidaQuandoValidarOuLancarEntaoNaoLanca()
    {
        // Arrange
        var xml = XmlNFComAssinada();

        // Act
        SchemasTeste.Validador.ValidarOuLancar(xml);

        // Assert
        Assert.IsTrue(true);
    }

    [TestMethod("Dado um XML com raiz NFCom em outro namespace, quando validado, então devolve erro de namespace")]
    public void DadoXmlEmOutroNamespaceQuandoValidadoEntaoErroDeNamespace()
    {
        // Arrange
        var xml = XmlNFComAssinada().Replace("xmlns=\"http://www.portalfiscal.inf.br/nfcom\"", "xmlns=\"urn:outro\"");

        // Act
        var erros = SchemasTeste.Validador.Validar(xml);

        // Assert
        Assert.AreEqual(1, erros.Count);
        StringAssert.Contains(erros[0], "namespace");
        StringAssert.Contains(erros[0], ValidadorSchemaNFCom.NamespaceNFCom);
    }

    [TestMethod("Dada uma raiz desconhecida no namespace da NFCom, quando validada, então devolve erro de mensagem desconhecida")]
    public void DadaRaizDesconhecidaQuandoValidadaEntaoErroDeMensagemDesconhecida()
    {
        // Arrange
        const string xml = "<retDistDFe xmlns=\"http://www.portalfiscal.inf.br/nfcom\" versao=\"1.00\"/>";

        // Act
        var erros = SchemasTeste.Validador.Validar(xml);

        // Assert
        Assert.AreEqual(1, erros.Count);
        StringAssert.Contains(erros[0], "retDistDFe");
        StringAssert.Contains(erros[0], "não corresponde");
    }

    [TestMethod("Dado um XML vazio ou mal formado, quando validado, então devolve erro sem lançar")]
    [DataRow(null, "não foi informado")]
    [DataRow("", "não foi informado")]
    [DataRow("<NFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\">", "mal formado")]
    public void DadoXmlVazioOuMalFormadoQuandoValidadoEntaoDevolveErro(string? xml, string trecho)
    {
        // Arrange / Act
        var erros = SchemasTeste.Validador.Validar(xml!);

        // Assert
        Assert.AreEqual(1, erros.Count);
        StringAssert.Contains(erros[0], trecho);
    }

    [TestMethod("Dado um XML com DOCTYPE e entidade externa, quando validado, então a entidade não é resolvida e há erro")]
    public void DadoXmlComEntidadeExternaQuandoValidadoEntaoNaoResolveEDevolveErro()
    {
        // Arrange
        var segredo = "SEGREDO-" + Guid.NewGuid().ToString("N");
        var arquivo = Path.Combine(Path.GetTempPath(), "nfcom-xxe-" + Guid.NewGuid().ToString("N") + ".txt");
        File.WriteAllText(arquivo, segredo);
        try
        {
            var uri = new Uri(arquivo).AbsoluteUri;
            var xml = "<?xml version=\"1.0\"?><!DOCTYPE consStatServNFCom [<!ENTITY xxe SYSTEM \"" + uri + "\">]>"
                    + "<consStatServNFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\" versao=\"1.00\"><tpAmb>2</tpAmb><xServ>&xxe;</xServ></consStatServNFCom>";

            // Act
            var erros = SchemasTeste.Validador.Validar(xml);
            var errosComSchema = SchemasTeste.Validador.Validar(xml, "consStatServNFCom_v1.00.xsd");

            // Assert
            Assert.IsTrue(erros.Count > 0, "O DOCTYPE deveria ser recusado.");
            Assert.IsTrue(errosComSchema.Count > 0, "O DOCTYPE deveria ser recusado também na validação por arquivo.");
            Assert.IsFalse(erros.Concat(errosComSchema).Any(e => e.Contains(segredo)), "O conteúdo da entidade externa foi lido.");
            Assert.IsTrue(erros.Any(e => e.Contains("DTD")), string.Join(" | ", erros));
        }
        finally
        {
            File.Delete(arquivo);
        }
    }

    [TestMethod("Dado um evento de cancelamento válido, quando validado, então o envelope e o detEvento passam")]
    public void DadoEventoDeCancelamentoValidoQuandoValidadoEntaoPassa()
    {
        // Arrange
        var xml = EventoDadosTeste.CancelamentoAssinado().ObterXmlString();

        // Act
        var erros = SchemasTeste.Validador.Validar(xml);

        // Assert
        Assert.AreEqual(0, erros.Count, string.Join(" | ", erros));
    }

    [TestMethod("Dado um cancelamento com xJust curto, quando validado, então o detEvento falha pelo schema evCancNFCom")]
    public void DadoCancelamentoComXJustCurtoQuandoValidadoEntaoDetEventoFalha()
    {
        // Arrange
        var xml = EventoDadosTeste.CancelamentoAssinado("curta").ObterXmlString();

        // Act
        var erros = SchemasTeste.Validador.Validar(xml);
        var errosSoEnvelope = SchemasTeste.Validador.Validar(xml, "eventoNFCom_v1.00.xsd");

        // Assert
        Assert.AreEqual(0, errosSoEnvelope.Count, "O envelope (xs:any skip) não valida o detalhe: " + string.Join(" | ", errosSoEnvelope));
        Assert.IsTrue(erros.Count > 0);
        Assert.IsTrue(erros.All(e => e.StartsWith("detEvento/evCancNFCom: ", StringComparison.Ordinal)), string.Join(" | ", erros));
        Assert.IsTrue(erros.Any(e => e.Contains("xJust")), string.Join(" | ", erros));
    }

    [TestMethod("Dado um detEvento com evento sem schema no pacote, quando validado, então devolve erro de schema desconhecido")]
    public void DadoDetEventoSemSchemaQuandoValidadoEntaoErroDeSchemaDesconhecido()
    {
        // Arrange
        var xml = EventoDadosTeste.CancelamentoAssinado().ObterXmlString()
            .Replace("<evCancNFCom>", "<evDesconhecido>").Replace("</evCancNFCom>", "</evDesconhecido>");

        // Act
        var erros = SchemasTeste.Validador.Validar(xml);

        // Assert
        Assert.IsTrue(erros.Any(e => e.Contains("evDesconhecido") && e.Contains(ValidadorSchemaNFCom.PacoteSchemasEmbutido)), string.Join(" | ", erros));
    }

    [TestMethod("Dada a pasta Schemas da saída dos testes, quando validada uma NFCom, então os schemas da pasta são usados")]
    public void DadaPastaDeSchemasQuandoValidadaEntaoUsaPasta()
    {
        // Arrange
        var validador = new ValidadorSchemaNFCom(SchemasTeste.DiretorioSaida);
        var xml = XmlNFComAssinada();

        // Act
        var erros = validador.Validar(xml);
        var errosInvalido = validador.Validar(xml.Replace("<verProc>Teste 1.0</verProc>", string.Empty));

        // Assert
        Assert.AreEqual(SchemasTeste.DiretorioSaida, validador.DiretorioSchemas);
        Assert.AreEqual(0, erros.Count, string.Join(" | ", erros));
        Assert.IsTrue(errosInvalido.Count > 0);
    }

    [TestMethod("Dada uma pasta sem os schemas, quando validada uma NFCom, então lança FileNotFoundException")]
    public void DadaPastaSemSchemasQuandoValidadaEntaoLancaFileNotFound()
    {
        // Arrange
        var pasta = Path.Combine(Path.GetTempPath(), "nfcom-sem-schemas-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(pasta);
        try
        {
            var validador = new ValidadorSchemaNFCom(pasta);
            var xml = XmlNFComAssinada();

            // Act / Assert
            Assert.ThrowsException<FileNotFoundException>(() => validador.Validar(xml));
        }
        finally
        {
            Directory.Delete(pasta, true);
        }
    }

    [TestMethod("Dada uma pasta vazia ou nula, quando criado o validador, então usa os schemas embutidos")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("  ")]
    public void DadaPastaVaziaQuandoCriadoEntaoUsaEmbutidos(string? pasta)
    {
        // Arrange / Act
        var validador = new ValidadorSchemaNFCom(pasta!);

        // Assert
        Assert.IsNull(validador.DiretorioSchemas);
    }

    [TestMethod("Dados os elementos raiz conhecidos, quando obtido o arquivo de schema, então devolve o XSD correspondente")]
    [DataRow("NFCom", "nfcom_v1.00.xsd")]
    [DataRow("nfcomProc", "procNFCom_v1.00.xsd")]
    [DataRow("eventoNFCom", "eventoNFCom_v1.00.xsd")]
    [DataRow("evCancNFCom", "evCancNFCom_v1.00.xsd")]
    [DataRow("evTribSN", "evTributacaoSN_v1.00.xsd")]
    [DataRow("retConsStatServNFCom", "retConsStatServNFCom_v1.00.xsd")]
    [DataRow("desconhecido", null)]
    [DataRow(null, null)]
    public void DadosElementosRaizQuandoObtidoArquivoEntaoDevolveXsd(string? raiz, string? esperado)
    {
        // Arrange / Act
        var arquivo = ValidadorSchemaNFCom.ObterArquivoSchema(raiz!);

        // Assert
        Assert.AreEqual(esperado, arquivo);
    }

    [TestMethod("Dados os retornos reais de status de MG e da SVRS, quando validados, então o de MG passa e o da SVRS falha pelo espaço no xMotivo")]
    public void DadosRetornosReaisDeStatusQuandoValidadosEntaoMgPassaESvrsFalha()
    {
        // Arrange / Act
        var errosMg = SchemasTeste.Validador.Validar(RetornosSefazTeste.StatusServicoMg);
        var errosSvrs = SchemasTeste.Validador.Validar(RetornosSefazTeste.StatusServicoSvrs);

        // Assert
        Assert.AreEqual(0, errosMg.Count, string.Join(" | ", errosMg));
        Assert.IsTrue(errosSvrs.Any(e => e.Contains("xMotivo")), "A SVRS devolve xMotivo com espaço final, fora do pattern TMotivo: " + string.Join(" | ", errosSvrs));
    }
}
