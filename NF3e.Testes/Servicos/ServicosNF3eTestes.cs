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
using System.Threading.Tasks;
using System.Xml;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NF3e.Classes.Flags;
using NF3e.Classes.Servicos.Evento;
using NF3e.Classes.Tributacao;
using NF3e.Servicos;
using NF3e.Servicos.Configuracao;
using NF3e.Servicos.Retornos;
using NF3e.Servicos.Wsdl;
using NF3e.Testes.Comum;
using NF3e.Testes.Servicos.Dubles;
using NF3e.Utils.Enderecos;
using NF3e.Utils.Extensoes;
using NF3e.Utils.Validacao;
using NF3eDocumento = NF3e.Classes.NF3e;

namespace NF3e.Testes.Servicos;

/// <summary>
/// Testes de <see cref="ServicosNF3e"/> com uma fábrica de clientes SOAP simulada (<see cref="FabricaWsdlFalsa"/>):
/// preparação, autorização síncrona, envio de XML assinado, consultas, cancelamento, certificado ausente e
/// desligamento da validação de schema.
/// </summary>
[TestClass]
public class ServicosNF3eTestes
{
    private const string NamespaceNF3e = "http://www.portalfiscal.inf.br/nf3e";
    private const string ChaveMg = RetornosSefazTeste.ChaveRejeicaoMg;
    private static readonly DateTimeOffset DataEvento = new DateTimeOffset(2026, 12, 15, 11, 0, 0, TimeSpan.FromHours(-3));

    private static ConfiguracaoServicoNF3e Configuracao(Estado uf = Estado.RS)
    {
        return new ConfiguracaoServicoNF3e { cUF = uf, tpAmb = TipoAmbiente.Homologacao, Certificado = CertificadoTeste.Certificado };
    }

    private static NF3eDocumento NF3eDe(Estado uf, string cMun)
    {
        var nf3e = NF3eDadosTeste.Base();
        nf3e.infNF3e.ide.cUF = uf;
        nf3e.infNF3e.ide.cMunFG = cMun;
        nf3e.infNF3e.emit.enderEmit.UF = uf;
        nf3e.infNF3e.emit.enderEmit.cMun = cMun;
        return nf3e;
    }

    private static string ChaveEnviada(XmlNode enviado)
    {
        var documento = enviado as XmlDocument ?? enviado.OwnerDocument!;
        var infNF3e = (XmlElement)documento.GetElementsByTagName("infNF3e", NamespaceNF3e)[0]!;
        return infNF3e.GetAttribute("Id").Substring(ExtNF3e.PrefixoId.Length);
    }

    private static string Texto(XmlNode enviado, string elemento)
    {
        var documento = enviado as XmlDocument ?? enviado.OwnerDocument!;
        return documento.GetElementsByTagName(elemento, NamespaceNF3e)[0]!.InnerText;
    }

    private static string OuterXml(XmlNode enviado)
    {
        return enviado is XmlDocument documento ? documento.DocumentElement!.OuterXml : enviado.OuterXml;
    }

    [TestMethod("Dada uma NF3e do RS, quando preparada, então devolve XML assinado, válido no XSD e com o QR Code da SVRS em homologação")]
    public void DadaNF3eDoRsQuandoPreparadaEntaoXmlAssinadoValidoComQrCode()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();
        nf3e.infNF3e.versao = null;
        using var servicos = new ServicosNF3e(Configuracao(), new FabricaWsdlFalsa("<x/>"));

        // Act
        var xml = servicos.Preparar(nf3e);

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
        Assert.AreEqual("1.00", nf3e.infNF3e.versao, "Versão do leiaute preenchida pela configuração.");
        Assert.AreEqual("https://dfe-portal.svrs.rs.gov.br/nf3e/qrCode?chNF3e=" + nf3e.ObterChave() + "&tpAmb=2", nf3e.infNF3eSupl.qrCodNF3e);
    }

    [TestMethod("Dada uma NF3e de MG, quando preparada, então o QR Code usa a URL de MG")]
    public void DadaNF3eDeMgQuandoPreparadaEntaoQrCodeDeMg()
    {
        // Arrange
        var nf3e = NF3eDe(Estado.MG, "3106200");
        using var servicos = new ServicosNF3e(Configuracao(Estado.RS), new FabricaWsdlFalsa("<x/>"));

        // Act
        var xml = servicos.Preparar(nf3e);

        // Assert
        StringAssert.Contains(xml, "<qrCodNF3e>https://portalsped.fazenda.mg.gov.br/portalnf3e/sistema/qrcode.xhtml?chNF3e=31");
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
    }

    [TestMethod("Dada uma NF3e sem ide, quando preparada, então lança ArgumentException")]
    public void DadaNF3eSemIdeQuandoPreparadaEntaoLanca()
    {
        // Arrange
        using var servicos = new ServicosNF3e(Configuracao(), new FabricaWsdlFalsa("<x/>"));
        var nf3e = NF3eDadosTeste.Base();
        nf3e.infNF3e.ide = null;

        // Act / Assert
        Assert.ThrowsException<ArgumentException>(() => servicos.Preparar(nf3e));
        Assert.ThrowsException<ArgumentException>(() => servicos.Preparar(null!));
    }

    [TestMethod("Dado um retNF3e com cStat 100, quando autorizada de forma assíncrona, então Autorizada é verdadeiro e o nf3eProc é válido no XSD")]
    public async Task DadoRetornoAutorizadoQuandoAutorizadaAsyncEntaoProcValido()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetNF3e(ChaveEnviada(enviado)));
        using var servicos = new ServicosNF3e(Configuracao(), fabrica);
        var nf3e = NF3eDadosTeste.Base();

        // Act
        var retorno = await servicos.AutorizarAsync(nf3e);

        // Assert
        Assert.IsTrue(retorno.Autorizada);
        Assert.IsNotNull(retorno.ProcXml);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.ProcXml));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(retorno.ProcXml));
        Assert.AreEqual(RetornosSefazTeste.NumeroProtocolo, retorno.Retorno.protNF3e.infProt.nProt);
        Assert.AreEqual(nf3e.ObterChave(), retorno.Retorno.protNF3e.infProt.chNF3e);
        Assert.AreEqual(1, fabrica.Chamadas.Count);
        Assert.AreEqual(ServicoNF3e.Recepcao, fabrica.Ultima.Servico);
        Assert.IsTrue(fabrica.Ultima.Assincrona);
        Assert.AreEqual(EnderecadorNF3e.ObterUrls(Estado.RS, TipoAmbiente.Homologacao).NF3eRecepcao, fabrica.Ultima.Configuracao.Url);
        Assert.IsNull(fabrica.Ultima.Contrato, "SVRS usa o contrato padrão.");
        Assert.AreSame(CertificadoTeste.Certificado, fabrica.Ultima.Configuracao.CertificadoDigital);
        Assert.AreEqual(retorno.EnvioXml, OuterXml(fabrica.Ultima.Enviado));
    }

    [TestMethod("Dado um retNF3e com cStat 100, quando autorizada de forma síncrona, então usa Executar e monta o nf3eProc")]
    public void DadoRetornoAutorizadoQuandoAutorizadaSincronaEntaoProcValido()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetNF3e(ChaveEnviada(enviado)));
        using var servicos = new ServicosNF3e(Configuracao(), fabrica);

        // Act
        var retorno = servicos.Autorizar(NF3eDadosTeste.Base());

        // Assert
        Assert.IsTrue(retorno.Autorizada);
        Assert.IsFalse(fabrica.Ultima.Assincrona);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.ProcXml));
    }

    [TestMethod("Dado um retNF3e com cStat 150, quando autorizada, então é considerada autorizada fora de prazo")]
    public async Task DadoRetornoAutorizadoForaDePrazoQuandoAutorizadaEntaoAutorizada()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetNF3e(ChaveEnviada(enviado), 150, "Autorizado o uso da NF3e, autorização fora de prazo"));
        using var servicos = new ServicosNF3e(Configuracao(), fabrica);

        // Act
        var retorno = await servicos.AutorizarAsync(NF3eDadosTeste.Base());

        // Assert
        Assert.IsTrue(retorno.Autorizada);
        Assert.IsNotNull(retorno.ProcXml);
    }

    [TestMethod("Dada a rejeição real 231 de MG, quando autorizada, então Autorizada é falso e não há nf3eProc")]
    public async Task DadaRejeicaoRealDeMgQuandoAutorizadaEntaoNaoAutorizada()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.RejeicaoMg231);
        using var servicos = new ServicosNF3e(Configuracao(Estado.MG), fabrica);
        var nf3e = NF3eDe(Estado.MG, "3169406");

        // Act
        var retorno = await servicos.AutorizarAsync(nf3e);

        // Assert
        Assert.IsFalse(retorno.Autorizada);
        Assert.IsNull(retorno.ProcXml);
        Assert.AreEqual(231, retorno.Retorno.cStat);
        Assert.AreEqual(231, retorno.Retorno.protNF3e.infProt.cStat);
        Assert.AreEqual("Rejeição: IE do emitente não vinculada ao CNPJ", retorno.Retorno.xMotivo);
        Assert.AreEqual(RetornosSefazTeste.RejeicaoMg231, retorno.RetornoXml);
        Assert.AreEqual("https://hnf3e.fazenda.mg.gov.br/nf3e/services/NF3eRecepcaoSinc", fabrica.Ultima.Configuracao.Url);
        Assert.AreEqual("NF3eRecepcao", fabrica.Ultima.Contrato!.NomeOperacao, "MG publica a operação com inicial maiúscula.");
    }

    [TestMethod("Dado um retNF3e de rejeição sem protNF3e, quando autorizada, então Autorizada é falso")]
    public async Task DadoRetornoSemProtocoloQuandoAutorizadaEntaoNaoAutorizada()
    {
        // Arrange
        const string retNF3e = "<retNF3e xmlns=\"http://www.portalfiscal.inf.br/nf3e\" versao=\"1.00\"><tpAmb>2</tpAmb><cUF>43</cUF><verAplic>RS20240708154558</verAplic><cStat>215</cStat><xMotivo>Rejeição: Falha no schema XML</xMotivo></retNF3e>";
        using var servicos = new ServicosNF3e(Configuracao(), new FabricaWsdlFalsa(retNF3e));

        // Act
        var retorno = await servicos.AutorizarAsync(NF3eDadosTeste.Base());

        // Assert
        Assert.IsFalse(retorno.Autorizada);
        Assert.IsNull(retorno.ProcXml);
        Assert.IsNull(retorno.Retorno.protNF3e);
    }

    [TestMethod("Dado um retNF3e com cStat 100 que a biblioteca não consegue ler, quando autorizada de forma assíncrona, então lança RetornoNaoProcessadoNF3eException com o XML enviado e a resposta bruta")]
    public async Task DadoRetornoAutorizadoIlegivelQuandoAutorizadaAsyncEntaoLancaComRespostaBruta()
    {
        // Arrange
        string? respostaSefaz = null;
        var fabrica = new FabricaWsdlFalsa(enviado => respostaSefaz = RetornoAutorizadoIlegivel(ChaveEnviada(enviado)));
        using var servicos = new ServicosNF3e(Configuracao(), fabrica);

        // Act
        var excecao = await Assert.ThrowsExceptionAsync<RetornoNaoProcessadoNF3eException>(() => servicos.AutorizarAsync(NF3eDadosTeste.Base()));

        // Assert
        Assert.AreEqual(respostaSefaz, excecao.RetornoXml);
        Assert.AreEqual(OuterXml(fabrica.Ultima.Enviado), excecao.EnvioXml);
        Assert.IsNotNull(excecao.InnerException);
        StringAssert.Contains(excecao.Message, "RetornoXml");
    }

    [TestMethod("Dado um retNF3e com cStat 100 que a biblioteca não consegue ler, quando autorizada de forma síncrona, então lança RetornoNaoProcessadoNF3eException com a resposta bruta")]
    public void DadoRetornoAutorizadoIlegivelQuandoAutorizadaSincronaEntaoLancaComRespostaBruta()
    {
        // Arrange
        string? respostaSefaz = null;
        var fabrica = new FabricaWsdlFalsa(enviado => respostaSefaz = RetornoAutorizadoIlegivel(ChaveEnviada(enviado)));
        using var servicos = new ServicosNF3e(Configuracao(), fabrica);

        // Act
        var excecao = Assert.ThrowsException<RetornoNaoProcessadoNF3eException>(() => servicos.Autorizar(NF3eDadosTeste.Base()));

        // Assert
        Assert.AreEqual(respostaSefaz, excecao.RetornoXml);
        Assert.AreEqual(OuterXml(fabrica.Ultima.Enviado), excecao.EnvioXml);
        Assert.IsNotNull(excecao.InnerException);
    }

    [TestMethod("Dado um XML assinado e um retNF3e ilegível, quando enviado, então lança RetornoNaoProcessadoNF3eException com o XML informado e a resposta bruta")]
    public async Task DadoXmlAssinadoERetornoIlegivelQuandoEnviadoEntaoLancaComRespostaBruta()
    {
        // Arrange
        using var preparador = new ServicosNF3e(Configuracao(), new FabricaWsdlFalsa("<x/>"));
        var xmlAssinado = preparador.Preparar(NF3eDadosTeste.Base());
        string? respostaSefaz = null;
        using var servicos = new ServicosNF3e(Configuracao(), new FabricaWsdlFalsa(enviado => respostaSefaz = RetornoAutorizadoIlegivel(ChaveEnviada(enviado))));

        // Act
        var excecao = await Assert.ThrowsExceptionAsync<RetornoNaoProcessadoNF3eException>(() => servicos.EnviarXmlAssinadoAsync(xmlAssinado));

        // Assert
        Assert.AreEqual(respostaSefaz, excecao.RetornoXml);
        Assert.AreEqual(xmlAssinado, excecao.EnvioXml);
    }

    [TestMethod("Dado um XML já assinado, quando enviado, então o XML enviado é exatamente o informado e a URL é da UF do documento")]
    public async Task DadoXmlAssinadoQuandoEnviadoEntaoEnviaExatamenteOInformado()
    {
        // Arrange
        using var preparador = new ServicosNF3e(Configuracao(), new FabricaWsdlFalsa("<x/>"));
        var xml = preparador.Preparar(NF3eDe(Estado.MG, "3106200"));
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetNF3e(ChaveEnviada(enviado)));
        using var servicos = new ServicosNF3e(Configuracao(Estado.RS), fabrica);

        // Act
        var retorno = await servicos.EnviarXmlAssinadoAsync(xml);

        // Assert
        Assert.AreEqual(xml, OuterXml(fabrica.Ultima.Enviado));
        Assert.AreEqual(xml, retorno.EnvioXml);
        Assert.AreEqual("https://hnf3e.fazenda.mg.gov.br/nf3e/services/NF3eRecepcaoSinc", fabrica.Ultima.Configuracao.Url);
        Assert.IsTrue(retorno.Autorizada);
        StringAssert.Contains(retorno.ProcXml, xml);
    }

    [TestMethod("Dado um XML assinado inválido no XSD, quando enviado, então lança ValidacaoSchemaNF3eException sem chamar o webservice")]
    public async Task DadoXmlAssinadoInvalidoQuandoEnviadoEntaoLancaSemChamar()
    {
        // Arrange
        using var preparador = new ServicosNF3e(Configuracao(), new FabricaWsdlFalsa("<x/>"));
        var xml = preparador.Preparar(NF3eDadosTeste.Base()).Replace("<verProc>Teste 1.0</verProc>", string.Empty);
        var fabrica = new FabricaWsdlFalsa("<x/>");
        using var servicos = new ServicosNF3e(Configuracao(), fabrica);

        // Act / Assert
        await Assert.ThrowsExceptionAsync<ValidacaoSchemaNF3eException>(() => servicos.EnviarXmlAssinadoAsync(xml));
        Assert.AreEqual(0, fabrica.Chamadas.Count);
    }

    [TestMethod("Dada uma chave de MG, quando consultada a situação, então envia consSitNF3e com a chave e o tpAmb à URL de MG")]
    public async Task DadaChaveDeMgQuandoConsultadaSituacaoEntaoEnviaConsultaAUrlDeMg()
    {
        // Arrange
        const string retorno = "<retConsSitNF3e xmlns=\"http://www.portalfiscal.inf.br/nf3e\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>W-1.11.14</verAplic><cStat>217</cStat><xMotivo>Rejeição: NF3e não consta na base de dados da SEFAZ</xMotivo><cUF>31</cUF></retConsSitNF3e>";
        var fabrica = new FabricaWsdlFalsa(retorno);
        using var servicos = new ServicosNF3e(Configuracao(Estado.RS), fabrica);

        // Act
        var resultado = await servicos.ConsultarSituacaoAsync(ChaveMg);

        // Assert
        Assert.AreEqual(ServicoNF3e.Consulta, fabrica.Ultima.Servico);
        Assert.AreEqual("https://hnf3e.fazenda.mg.gov.br/nf3e/services/NF3eConsulta", fabrica.Ultima.Configuracao.Url);
        Assert.AreEqual("NF3eConsulta/NF3eConsultaNF", fabrica.Ultima.Contrato!.NomeServico + "/" + fabrica.Ultima.Contrato.NomeOperacao);
        Assert.AreEqual("consSitNF3e", (fabrica.Ultima.Enviado as XmlDocument)!.DocumentElement!.LocalName);
        Assert.AreEqual(ChaveMg, Texto(fabrica.Ultima.Enviado, "chNF3e"));
        Assert.AreEqual("2", Texto(fabrica.Ultima.Enviado, "tpAmb"));
        Assert.AreEqual("CONSULTAR", Texto(fabrica.Ultima.Enviado, "xServ"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(resultado.EnvioXml));
        Assert.AreEqual(217, resultado.Retorno.cStat);
        Assert.AreEqual(Estado.MG, resultado.Retorno.cUF);
    }

    [TestMethod("Dada uma chave inválida, quando consultada a situação, então lança ArgumentException sem chamar o webservice")]
    [DataRow(null)]
    [DataRow("3126120869854300013666001897338190102771197")]
    [DataRow("00261208698543000136660018973381901027711979")]
    [DataRow("AB261208698543000136660018973381901027711979")]
    public async Task DadaChaveInvalidaQuandoConsultadaSituacaoEntaoLanca(string? chave)
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa("<x/>");
        using var servicos = new ServicosNF3e(Configuracao(), fabrica);

        // Act / Assert
        await Assert.ThrowsExceptionAsync<ArgumentException>(() => servicos.ConsultarSituacaoAsync(chave!));
        Assert.AreEqual(0, fabrica.Chamadas.Count);
    }

    [TestMethod("Dado o retorno real de status de MG, quando consultado o status, então interpreta cStat, cUF, tMed e dhRetorno")]
    public async Task DadoRetornoRealDeMgQuandoConsultadoStatusEntaoInterpreta()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.StatusServicoMg);
        using var servicos = new ServicosNF3e(Configuracao(Estado.MG), fabrica);

        // Act
        var resultado = await servicos.ConsultarStatusServicoAsync();

        // Assert
        Assert.AreEqual(ServicoNF3e.StatusServico, fabrica.Ultima.Servico);
        Assert.AreEqual("https://hnf3e.fazenda.mg.gov.br/nf3e/services/NF3eStatusServico", fabrica.Ultima.Configuracao.Url);
        Assert.AreEqual("STATUS", Texto(fabrica.Ultima.Enviado, "xServ"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(resultado.EnvioXml));
        var ret = resultado.Retorno;
        Assert.AreEqual(107, ret.cStat);
        Assert.AreEqual("Serviço em Operação", ret.xMotivo);
        Assert.AreEqual(Estado.MG, ret.cUF);
        Assert.AreEqual(TipoAmbiente.Homologacao, ret.tpAmb);
        Assert.AreEqual("W-1.11.14", ret.verAplic);
        Assert.AreEqual(0, ret.tMed);
        Assert.AreEqual(new DateTimeOffset(2026, 12, 15, 9, 35, 12, TimeSpan.FromHours(-3)), ret.dhRecbto);
        Assert.AreEqual(new DateTimeOffset(2026, 12, 15, 9, 35, 12, TimeSpan.FromHours(-3)), ret.dhRetorno);
        Assert.AreEqual(RetornosSefazTeste.StatusServicoMg, resultado.RetornoXml);
    }

    [TestMethod("Dado o retorno real de status da SVRS, quando consultado o status, então interpreta sem dhRetorno e preserva o xMotivo")]
    public async Task DadoRetornoRealDaSvrsQuandoConsultadoStatusEntaoInterpreta()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.StatusServicoSvrs);
        using var servicos = new ServicosNF3e(Configuracao(Estado.RS), fabrica);

        // Act
        var resultado = await servicos.ConsultarStatusServicoAsync();

        // Assert
        Assert.AreEqual("https://nf3e-homologacao.svrs.rs.gov.br/ws/nf3eStatusServico/nf3eStatusServico.asmx", fabrica.Ultima.Configuracao.Url);
        var ret = resultado.Retorno;
        Assert.AreEqual(107, ret.cStat);
        Assert.AreEqual("Serviço em Operação ", ret.xMotivo);
        Assert.AreEqual(Estado.RS, ret.cUF);
        Assert.AreEqual(1, ret.tMed);
        Assert.IsNull(ret.dhRetorno);
        Assert.IsNull(ret.xObs);
    }

    [TestMethod("Dada uma chave de MG e um retorno 135, quando cancelada, então envia eventoNF3e 110111 assinado e devolve o procEventoNF3e válido")]
    public async Task DadaChaveDeMgERetorno135QuandoCanceladaEntaoEnviaEventoEDevolveProc()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(_ => RetornosSefazTeste.RetEventoNF3e(ChaveMg, 135, "110111", "31"));
        using var servicos = new ServicosNF3e(Configuracao(Estado.RS), fabrica);

        // Act
        var retorno = await servicos.CancelarAsync(ChaveMg, "08698543000136", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento);

        // Assert
        var enviado = fabrica.Ultima.Enviado;
        Assert.AreEqual(ServicoNF3e.RecepcaoEvento, fabrica.Ultima.Servico);
        Assert.AreEqual("https://hnf3e.fazenda.mg.gov.br/nf3e/services/NF3eRecepcaoEvento", fabrica.Ultima.Configuracao.Url);
        Assert.AreEqual("eventoNF3e", (enviado as XmlDocument)!.DocumentElement!.LocalName);
        Assert.AreEqual("110111", Texto(enviado, "tpEvento"));
        Assert.AreEqual("31", Texto(enviado, "cOrgao"));
        Assert.AreEqual("1", Texto(enviado, "nSeqEvento"));
        Assert.AreEqual("08698543000136", Texto(enviado, "CNPJ"));
        Assert.AreEqual("2026-12-15T11:00:00-03:00", Texto(enviado, "dhEvento"));
        Assert.AreEqual("ID110111" + ChaveMg + "001", ((XmlElement)(enviado as XmlDocument)!.GetElementsByTagName("infEvento", NamespaceNF3e)[0]!).GetAttribute("Id"));
        Assert.AreEqual(RetornosSefazTeste.NumeroProtocolo, Texto(enviado, "nProt"));
        Assert.AreEqual(EventoDadosTeste.JustificativaValida, Texto(enviado, "xJust"));
        Assert.AreEqual("Cancelamento", Texto(enviado, "descEvento"));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(retorno.EnvioXml));
        Assert.IsTrue(retorno.Registrado);
        Assert.IsNotNull(retorno.ProcXml);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.ProcXml));
        Assert.AreEqual(TipoEventoNF3e.Cancelamento, retorno.Retorno.infEvento.TipoEvento);
    }

    [TestMethod("Dada uma NF3e autorizada, quando vinculado o pagamento, então envia o evento 110300 com o pgto, válido no XSD")]
    public async Task DadaNF3eAutorizadaQuandoVinculadoPagamentoEntaoEnviaEvento110300()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNF3e(EventoDadosTeste.Chave, 135, "110300"));
        using var servicos = new ServicosNF3e(Configuracao(), fabrica);
        var pagamento = new PagamentoRTC { nPag = "1", idTransacao = "TX1", tpMeioPgto = "17", CNPJReceb = "12345678000190", CNPJBasePSP = "12345678" };

        // Act
        var retorno = await servicos.VincularPagamentoAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, pagamento, 2, DataEvento);

        // Assert
        var enviado = fabrica.Ultima.Enviado;
        Assert.AreEqual(ServicoNF3e.RecepcaoEvento, fabrica.Ultima.Servico);
        Assert.AreEqual("110300", Texto(enviado, "tpEvento"));
        Assert.AreEqual("2", Texto(enviado, "nSeqEvento"));
        Assert.AreEqual("Vinculação do Pagamento", Texto(enviado, "descEvento"));
        StringAssert.Contains(retorno.EnvioXml, "idTransacao=\"TX1\"");
        Assert.AreEqual("ID110300" + EventoDadosTeste.Chave + "002", ((XmlElement)(enviado as XmlDocument)!.GetElementsByTagName("infEvento", NamespaceNF3e)[0]!).GetAttribute("Id"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.EnvioXml));
        Assert.IsTrue(retorno.Registrado);
    }

    [TestMethod("Dada uma vinculação registrada, quando cancelada a vinculação, então envia o evento 110301 com os dois protocolos, válido no XSD")]
    public async Task DadaVinculacaoQuandoCanceladaEntaoEnviaEvento110301()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNF3e(EventoDadosTeste.Chave, 135, "110301"));
        using var servicos = new ServicosNF3e(Configuracao(), fabrica);

        // Act
        var retorno = await servicos.CancelarVinculacaoPagamentoAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, "3432600000000099", 1, DataEvento);

        // Assert
        var enviado = fabrica.Ultima.Enviado;
        Assert.AreEqual("110301", Texto(enviado, "tpEvento"));
        Assert.AreEqual("3432600000000099", Texto(enviado, "nProtVincPgto"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.EnvioXml));
        Assert.IsTrue(retorno.Registrado);
    }

    [TestMethod("Dado um pagamento nulo, quando vinculado, então lança ArgumentNullException sem chamar a SEFAZ")]
    public async Task DadoPagamentoNuloQuandoVinculadoEntaoLanca()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa("<x/>");
        using var servicos = new ServicosNF3e(Configuracao(), fabrica);

        // Act / Assert
        await Assert.ThrowsExceptionAsync<ArgumentNullException>(() => servicos.VincularPagamentoAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, null!));
        Assert.AreEqual(0, fabrica.Chamadas.Count);
    }

    [TestMethod("Dado um retorno de rejeição do evento, quando cancelada, então Registrado é falso e não há procEventoNF3e")]
    public async Task DadoRetornoDeRejeicaoQuandoCanceladaEntaoSemProc()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNF3e(EventoDadosTeste.Chave, 501));
        using var servicos = new ServicosNF3e(Configuracao(), fabrica);

        // Act
        var retorno = await servicos.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento);

        // Assert
        Assert.IsFalse(retorno.Registrado);
        Assert.IsNull(retorno.ProcXml);
        Assert.AreEqual(501, retorno.Retorno.infEvento.cStat);
        Assert.AreEqual("43", Texto(fabrica.Ultima.Enviado, "cOrgao"));
    }

    [TestMethod("Dado um retEventoNF3e 135 que a biblioteca não consegue ler, quando cancelada, então lança RetornoNaoProcessadoNF3eException com o evento enviado e a resposta bruta")]
    public async Task DadoRetornoDeEventoIlegivelQuandoCanceladaEntaoLancaComRespostaBruta()
    {
        // Arrange
        var respostaSefaz = RetornosSefazTeste.RetEventoNF3e(EventoDadosTeste.Chave).Replace("<infEvento><tpAmb>2</tpAmb>", "<infEvento><tpAmb>9</tpAmb>");
        var fabrica = new FabricaWsdlFalsa(respostaSefaz);
        using var servicos = new ServicosNF3e(Configuracao(), fabrica);

        // Act
        var excecao = await Assert.ThrowsExceptionAsync<RetornoNaoProcessadoNF3eException>(() => servicos.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento));

        // Assert
        Assert.AreEqual(respostaSefaz, excecao.RetornoXml);
        Assert.AreEqual(OuterXml(fabrica.Ultima.Enviado), excecao.EnvioXml);
        Assert.IsNotNull(excecao.InnerException);
    }

    [TestMethod("Dada uma chave inválida, quando cancelada, então lança ArgumentException")]
    public async Task DadaChaveInvalidaQuandoCanceladaEntaoLanca()
    {
        // Arrange
        using var servicos = new ServicosNF3e(Configuracao(), new FabricaWsdlFalsa("<x/>"));

        // Act / Assert
        await Assert.ThrowsExceptionAsync<ArgumentException>(() => servicos.CancelarAsync("123", "12345678000190", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida));
    }

    [TestMethod("Dada uma configuração sem certificado, quando chamados os serviços, então lança InvalidOperationException sem chamar o webservice")]
    public async Task DadaConfiguracaoSemCertificadoQuandoChamadosEntaoLanca()
    {
        // Arrange
        var configuracao = Configuracao();
        configuracao.Certificado = null;
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.StatusServicoSvrs);
        using var servicos = new ServicosNF3e(configuracao, fabrica);

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => servicos.Preparar(NF3eDadosTeste.Base()));
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => servicos.AutorizarAsync(NF3eDadosTeste.Base()));
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => servicos.ConsultarStatusServicoAsync());
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => servicos.ConsultarSituacaoAsync(ChaveMg));
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => servicos.CancelarAsync(ChaveMg, "08698543000136", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento));
        Assert.AreEqual(0, fabrica.Chamadas.Count);
    }

    [TestMethod("Dada uma NF3e fora do XSD, quando preparada com ValidarSchemas desligado, então não valida; ligado, lança")]
    public void DadaNF3eForaDoXsdQuandoPreparadaSemValidacaoEntaoNaoValida()
    {
        // Arrange
        var semValidacao = Configuracao();
        semValidacao.ValidarSchemas = false;
        var nf3eSemValidacao = NF3eDadosTeste.Base();
        nf3eSemValidacao.infNF3e.ide.verProc = null;
        var nf3eComValidacao = NF3eDadosTeste.Base();
        nf3eComValidacao.infNF3e.ide.verProc = null;
        using var servicosSemValidacao = new ServicosNF3e(semValidacao, new FabricaWsdlFalsa("<x/>"));
        using var servicosComValidacao = new ServicosNF3e(Configuracao(), new FabricaWsdlFalsa("<x/>"));

        // Act
        var xml = servicosSemValidacao.Preparar(nf3eSemValidacao);

        // Assert
        Assert.IsFalse(xml.Contains("<verProc>"));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
        var excecao = Assert.ThrowsException<ValidacaoSchemaNF3eException>(() => servicosComValidacao.Preparar(nf3eComValidacao));
        StringAssert.Contains(excecao.Message, "verProc");
    }

    [TestMethod("Dado um cancelamento com xJust curto, quando cancelado com ValidarSchemas desligado, então envia; ligado, lança pelo schema do evento")]
    public async Task DadoCancelamentoComXJustCurtoQuandoCanceladoEntaoValidacaoDecide()
    {
        // Arrange
        var semValidacao = Configuracao();
        semValidacao.ValidarSchemas = false;
        var fabricaSem = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNF3e(EventoDadosTeste.Chave, 501));
        var fabricaCom = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNF3e(EventoDadosTeste.Chave, 501));
        using var servicosSem = new ServicosNF3e(semValidacao, fabricaSem);
        using var servicosCom = new ServicosNF3e(Configuracao(), fabricaCom);

        // Act
        await servicosSem.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, "curta", DataEvento);

        // Assert
        Assert.AreEqual(1, fabricaSem.Chamadas.Count);
        var excecao = await Assert.ThrowsExceptionAsync<ValidacaoSchemaNF3eException>(() =>
            servicosCom.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, "curta", DataEvento));
        StringAssert.Contains(excecao.Message, "detEvento/evCancNF3e");
        Assert.AreEqual(0, fabricaCom.Chamadas.Count);
    }

    [TestMethod("Dados endereços próprios na configuração, quando consultado o status, então usa a URL configurada")]
    public async Task DadosEnderecosPropriosQuandoConsultadoStatusEntaoUsaUrlConfigurada()
    {
        // Arrange
        var configuracao = Configuracao();
        configuracao.Urls = new UrlNF3e { NF3eStatusServico = "http://localhost:9999/simulador/status" };
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.StatusServicoSvrs);
        using var servicos = new ServicosNF3e(configuracao, fabrica);

        // Act
        await servicos.ConsultarStatusServicoAsync();

        // Assert
        Assert.AreEqual("http://localhost:9999/simulador/status", fabrica.Ultima.Configuracao.Url);
        Assert.AreEqual(configuracao.TimeOut, fabrica.Ultima.Configuracao.TimeOut);
        Assert.AreEqual("1.00", fabrica.Ultima.Configuracao.Versao);
        Assert.AreEqual("43", fabrica.Ultima.Configuracao.CodigoIbgeEstado);
    }

    [TestMethod("Dada uma pasta de schemas na configuração, quando preparada a NF3e, então a validação usa a pasta")]
    public void DadaPastaDeSchemasNaConfiguracaoQuandoPreparadaEntaoUsaPasta()
    {
        // Arrange
        var comPastaValida = Configuracao();
        comPastaValida.DiretorioSchemas = SchemasTeste.DiretorioSaida;
        var comPastaInexistente = Configuracao();
        comPastaInexistente.DiretorioSchemas = Path.Combine(Path.GetTempPath(), "nf3e-inexistente-" + Guid.NewGuid().ToString("N"));
        using var servicosValida = new ServicosNF3e(comPastaValida, new FabricaWsdlFalsa("<x/>"));
        using var servicosInexistente = new ServicosNF3e(comPastaInexistente, new FabricaWsdlFalsa("<x/>"));

        // Act
        var xml = servicosValida.Preparar(NF3eDadosTeste.Base());

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        Assert.ThrowsException<FileNotFoundException>(() => servicosInexistente.Preparar(NF3eDadosTeste.Base()));
    }

    [TestMethod("Dada uma configuração nula, quando criada a fachada, então lança ArgumentNullException")]
    public void DadaConfiguracaoNulaQuandoCriadaEntaoLanca()
    {
        // Arrange / Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => new ServicosNF3e(null!));
    }

    /// <summary>
    /// retNF3e autorizado (cStat 100) com um tpAmb fora do domínio no protocolo: simula uma resposta que a biblioteca
    /// não consegue desserializar, embora a NF3e esteja autorizada na SEFAZ.
    /// </summary>
    private static string RetornoAutorizadoIlegivel(string chave)
    {
        return RetornosSefazTeste.RetNF3e(chave).Replace("<infProt><tpAmb>2</tpAmb>", "<infProt><tpAmb>9</tpAmb>");
    }
}
