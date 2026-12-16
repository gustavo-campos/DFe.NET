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
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFCom.Classes.Servicos.Evento;
using NFCom.Testes.Comum;
using NFCom.Utils.Extensoes;

namespace NFCom.Testes.Utils.Extensoes;

/// <summary>
/// Testes de <see cref="ExtEventoNFCom"/>: Id do evento ("ID" + tpEvento + chave + nSeqEvento com 3 dígitos),
/// assinatura verificável e validade do cancelamento serializado no XSD (envelope e detEvento).
/// </summary>
[TestClass]
public class ExtEventoNFComTestes
{
    [TestMethod("Dado um evento de cancelamento, quando gerado o Id, então segue ID + tpEvento + chave + nSeqEvento com 3 dígitos")]
    [DataRow(1, "001")]
    [DataRow(12, "012")]
    [DataRow(999, "999")]
    public void DadoEventoQuandoGeradoIdEntaoSegueFormato(int nSeqEvento, string sequencia)
    {
        // Arrange
        var evento = EventoDadosTeste.Cancelamento();
        evento.infEvento.nSeqEvento = nSeqEvento;

        // Act
        var id = evento.GerarId();

        // Assert
        Assert.AreEqual("ID110111" + EventoDadosTeste.Chave + sequencia, id);
        Assert.AreEqual(id, evento.infEvento.Id);
        Assert.AreEqual(55, id.Length);
    }

    [TestMethod("Dado um evento com nSeqEvento fora de 1 a 999, quando gerado o Id, então lança InvalidOperationException")]
    [DataRow(0)]
    [DataRow(1000)]
    [DataRow(-1)]
    public void DadoEventoComSequenciaInvalidaQuandoGeradoIdEntaoLanca(int nSeqEvento)
    {
        // Arrange
        var evento = EventoDadosTeste.Cancelamento();
        evento.infEvento.nSeqEvento = nSeqEvento;

        // Act
        var excecao = Assert.ThrowsException<InvalidOperationException>(() => evento.GerarId());

        // Assert
        StringAssert.Contains(excecao.Message, "nSeqEvento");
    }

    [TestMethod("Dado um evento com tpEvento sem 6 dígitos, quando gerado o Id, então lança InvalidOperationException")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("11011")]
    [DataRow("1101110")]
    public void DadoEventoComTpEventoInvalidoQuandoGeradoIdEntaoLanca(string? tpEvento)
    {
        // Arrange
        var evento = EventoDadosTeste.Cancelamento();
        evento.infEvento.tpEvento = tpEvento!;

        // Act
        var excecao = Assert.ThrowsException<InvalidOperationException>(() => evento.GerarId());

        // Assert
        StringAssert.Contains(excecao.Message, "tpEvento");
    }

    [TestMethod("Dado um evento com chave sem 44 caracteres, quando gerado o Id, então lança InvalidOperationException")]
    [DataRow(null)]
    [DataRow("4326121234567800019062001000000001100000001")]
    public void DadoEventoComChaveInvalidaQuandoGeradoIdEntaoLanca(string? chave)
    {
        // Arrange
        var evento = EventoDadosTeste.Cancelamento();
        evento.infEvento.chNFCom = chave!;

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => evento.GerarId());
    }

    [TestMethod("Dado um evento nulo ou sem infEvento, quando gerado o Id, então lança ArgumentNullException")]
    public void DadoEventoNuloQuandoGeradoIdEntaoLancaArgumentNull()
    {
        // Arrange
        EventoNFCom? nulo = null;
        var semInf = new EventoNFCom();

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => nulo!.GerarId());
        Assert.ThrowsException<ArgumentNullException>(() => semInf.GerarId());
    }

    [TestMethod("Dado um evento com Id, quando assinado e serializado, então a assinatura confere")]
    public void DadoEventoComIdQuandoAssinadoEntaoAssinaturaConfere()
    {
        // Arrange
        var evento = EventoDadosTeste.Cancelamento();
        evento.GerarId();

        // Act
        evento.Assinar(CertificadoTeste.Certificado);
        var xml = evento.ObterXmlString();

        // Assert
        StringAssert.Contains(xml, "<Reference URI=\"#" + evento.infEvento.Id + "\">");
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
        Assert.IsFalse(CertificadoTeste.AssinaturaConfere(xml.Replace(EventoDadosTeste.JustificativaValida, "Justificativa adulterada depois")));
    }

    [TestMethod("Dado um evento sem Id, quando assinado, então lança InvalidOperationException")]
    public void DadoEventoSemIdQuandoAssinadoEntaoLanca()
    {
        // Arrange
        var evento = EventoDadosTeste.Cancelamento();

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => evento.Assinar(CertificadoTeste.Certificado));
    }

    [TestMethod("Dado um evento com Id, quando assinado sem certificado, então lança ArgumentNullException")]
    public void DadoEventoQuandoAssinadoSemCertificadoEntaoLanca()
    {
        // Arrange
        var evento = EventoDadosTeste.Cancelamento();
        evento.GerarId();

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => evento.Assinar(null!));
    }

    [TestMethod("Dado um cancelamento assinado, quando serializado, então eventoNFCom e detEvento/evCancNFCom são válidos no XSD")]
    public void DadoCancelamentoAssinadoQuandoSerializadoEntaoValidoNoXsd()
    {
        // Arrange
        var evento = EventoDadosTeste.CancelamentoAssinado();

        // Act
        var xml = evento.ObterXmlString();

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        StringAssert.Contains(xml, "<tpEvento>110111</tpEvento>");
        StringAssert.Contains(xml, "<detEvento versaoEvento=\"1.00\"><evCancNFCom><descEvento>Cancelamento</descEvento>");
        StringAssert.Contains(xml, "<dhEvento>2026-12-15T11:00:00-03:00</dhEvento>");
    }

    [TestMethod("Dado um evento nulo, quando serializado, então lança ArgumentNullException")]
    public void DadoEventoNuloQuandoSerializadoEntaoLanca()
    {
        // Arrange
        EventoNFCom? evento = null;

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => evento!.ObterXmlString());
    }
}
