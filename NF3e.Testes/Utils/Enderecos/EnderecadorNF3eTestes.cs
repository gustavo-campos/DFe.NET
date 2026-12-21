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
using System.Linq;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NF3e.Utils.Enderecos;

namespace NF3e.Testes.Utils.Enderecos;

/// <summary>
/// Testes de <see cref="EnderecadorNF3e"/>: autorizador por UF (MG, MS, MT e PR próprios; as demais na SVRS) e URLs
/// dos webservices e do QR Code publicadas no Portal da NF3e.
/// </summary>
[TestClass]
public class EnderecadorNF3eTestes
{
    [TestMethod("Dadas as UFs com autorizador próprio, quando obtido o autorizador, então devolve MG, MS, MT ou PR")]
    [DataRow(Estado.MG, AutorizadorNF3e.MG)]
    [DataRow(Estado.MS, AutorizadorNF3e.MS)]
    [DataRow(Estado.MT, AutorizadorNF3e.MT)]
    [DataRow(Estado.PR, AutorizadorNF3e.PR)]
    [DataRow(Estado.RS, AutorizadorNF3e.SVRS)]
    public void DadasUfsComAutorizadorProprioQuandoObtidoEntaoDevolveAutorizador(Estado uf, AutorizadorNF3e esperado)
    {
        // Arrange / Act
        var autorizador = EnderecadorNF3e.ObterAutorizador(uf);

        // Assert
        Assert.AreEqual(esperado, autorizador);
    }

    [TestMethod("Dada qualquer outra UF, quando obtido o autorizador, então devolve a SVRS")]
    public void DadaQualquerOutraUfQuandoObtidoEntaoDevolveSvrs()
    {
        // Arrange
        var proprias = new[] { Estado.MG, Estado.MS, Estado.MT, Estado.PR };
        var outras = Enum.GetValues(typeof(Estado)).Cast<Estado>().Where(uf => !proprias.Contains(uf)).ToList();

        // Act
        var naoSvrs = outras.Where(uf => EnderecadorNF3e.ObterAutorizador(uf) != AutorizadorNF3e.SVRS).ToList();

        // Assert
        Assert.IsTrue(outras.Count >= 23);
        Assert.AreEqual(0, naoSvrs.Count, "UFs fora da SVRS: " + string.Join(", ", naoSvrs));
    }

    [TestMethod("Dado um autorizador e um ambiente, quando obtidas as URLs, então devolve os endereços do Portal da NF3e")]
    [DataRow(AutorizadorNF3e.MG, TipoAmbiente.Producao, "https://nf3e.fazenda.mg.gov.br/nf3e/services/NF3eRecepcaoSinc", "https://nf3e.fazenda.mg.gov.br/nf3e/services/NF3eConsulta", "https://nf3e.fazenda.mg.gov.br/nf3e/services/NF3eStatusServico", "https://nf3e.fazenda.mg.gov.br/nf3e/services/NF3eRecepcaoEvento", "https://portalsped.fazenda.mg.gov.br/portalnf3e/sistema/qrcode.xhtml")]
    [DataRow(AutorizadorNF3e.MG, TipoAmbiente.Homologacao, "https://hnf3e.fazenda.mg.gov.br/nf3e/services/NF3eRecepcaoSinc", "https://hnf3e.fazenda.mg.gov.br/nf3e/services/NF3eConsulta", "https://hnf3e.fazenda.mg.gov.br/nf3e/services/NF3eStatusServico", "https://hnf3e.fazenda.mg.gov.br/nf3e/services/NF3eRecepcaoEvento", "https://portalsped.fazenda.mg.gov.br/portalnf3e/sistema/qrcode.xhtml")]
    [DataRow(AutorizadorNF3e.MS, TipoAmbiente.Producao, "https://nf3e.sefaz.ms.gov.br/ws/NF3eRecepcaoSinc", "https://nf3e.sefaz.ms.gov.br/ws/NF3eConsulta", "https://nf3e.sefaz.ms.gov.br/ws/NF3eStatusServico", "https://nf3e.sefaz.ms.gov.br/ws/NF3eRecepcaoEvento", EnderecadorNF3e.QrCodeMs)]
    [DataRow(AutorizadorNF3e.MS, TipoAmbiente.Homologacao, "https://hom.nf3e.sefaz.ms.gov.br/ws/NF3eRecepcaoSinc", "https://hom.nf3e.sefaz.ms.gov.br/ws/NF3eConsulta", "https://hom.nf3e.sefaz.ms.gov.br/ws/NF3eStatusServico", "https://hom.nf3e.sefaz.ms.gov.br/ws/NF3eRecepcaoEvento", EnderecadorNF3e.QrCodeMs)]
    [DataRow(AutorizadorNF3e.MT, TipoAmbiente.Producao, "https://nfe.sefaz.mt.gov.br/nf3ews/services/NF3eRecepcao", "https://nfe.sefaz.mt.gov.br/nf3ews/services/NF3eConsultaNF", "https://nfe.sefaz.mt.gov.br/nf3ews/services/NF3eStatusServico", "https://nfe.sefaz.mt.gov.br/nf3ews/services/NF3eRecepcaoEvento", "https://www.sefaz.mt.gov.br/nf3e/QRCode")]
    [DataRow(AutorizadorNF3e.MT, TipoAmbiente.Homologacao, "https://homologacao.sefaz.mt.gov.br/nf3ews/services/NF3eRecepcao", "https://homologacao.sefaz.mt.gov.br/nf3ews/services/NF3eConsultaNF", "https://homologacao.sefaz.mt.gov.br/nf3ews/services/NF3eStatusServico", "https://homologacao.sefaz.mt.gov.br/nf3ews/services/NF3eRecepcaoEvento", "https://homologacao.sefaz.mt.gov.br/nf3e/QRCode")]
    [DataRow(AutorizadorNF3e.PR, TipoAmbiente.Producao, "https://nf3e.fazenda.pr.gov.br/nf3e/NF3eRecepcaoSinc", "https://nf3e.fazenda.pr.gov.br/nf3e/NF3eConsulta", "https://nf3e.fazenda.pr.gov.br/nf3e/NF3eStatusServico", "https://nf3e.fazenda.pr.gov.br/nf3e/NF3eRecepcaoEvento", EnderecadorNF3e.QrCodeSvrs)]
    [DataRow(AutorizadorNF3e.PR, TipoAmbiente.Homologacao, "https://homologacao.nf3e.fazenda.pr.gov.br/nf3e/NF3eRecepcaoSinc", "https://homologacao.nf3e.fazenda.pr.gov.br/nf3e/NF3eConsulta", "https://homologacao.nf3e.fazenda.pr.gov.br/nf3e/NF3eStatusServico", "https://homologacao.nf3e.fazenda.pr.gov.br/nf3e/NF3eRecepcaoEvento", EnderecadorNF3e.QrCodeSvrs)]
    [DataRow(AutorizadorNF3e.SVRS, TipoAmbiente.Producao, "https://nf3e.svrs.rs.gov.br/ws/nf3eRecepcaoSinc/nf3eRecepcaoSinc.asmx", "https://nf3e.svrs.rs.gov.br/ws/nf3eConsulta/nf3eConsulta.asmx", "https://nf3e.svrs.rs.gov.br/ws/nf3eStatusServico/nf3eStatusServico.asmx", "https://nf3e.svrs.rs.gov.br/ws/nf3eRecepcaoEvento/nf3eRecepcaoEvento.asmx", EnderecadorNF3e.QrCodeSvrs)]
    [DataRow(AutorizadorNF3e.SVRS, TipoAmbiente.Homologacao, "https://nf3e-homologacao.svrs.rs.gov.br/ws/nf3eRecepcaoSinc/nf3eRecepcaoSinc.asmx", "https://nf3e-homologacao.svrs.rs.gov.br/ws/nf3eConsulta/nf3eConsulta.asmx", "https://nf3e-homologacao.svrs.rs.gov.br/ws/nf3eStatusServico/nf3eStatusServico.asmx", "https://nf3e-homologacao.svrs.rs.gov.br/ws/nf3eRecepcaoEvento/nf3eRecepcaoEvento.asmx", EnderecadorNF3e.QrCodeSvrs)]
    public void DadoAutorizadorEAmbienteQuandoObtidasUrlsEntaoDevolveEnderecosDoPortal(AutorizadorNF3e autorizador, TipoAmbiente ambiente, string recepcao, string consulta, string status, string evento, string qrCode)
    {
        // Arrange / Act
        var urls = EnderecadorNF3e.ObterUrls(autorizador, ambiente);

        // Assert
        Assert.AreEqual(autorizador, urls.Autorizador);
        Assert.AreEqual(recepcao, urls.NF3eRecepcao);
        Assert.AreEqual(consulta, urls.NF3eConsulta);
        Assert.AreEqual(status, urls.NF3eStatusServico);
        Assert.AreEqual(evento, urls.NF3eRecepcaoEvento);
        Assert.AreEqual(qrCode, urls.QrCode);
    }

    [TestMethod("Dado um autorizador, quando obtidas as URLs, então namespace e soapAction seguem o ?wsdl publicado por ele")]
    [DataRow(AutorizadorNF3e.MT, "NF3eRecepcao/nf3eRecepcao", "NF3eConsultaNF/nf3eConsultaNF", null, null)]
    [DataRow(AutorizadorNF3e.MG, "NF3eRecepcaoSinc/NF3eRecepcao", "NF3eConsulta/NF3eConsultaNF", "NF3eStatusServico/NF3eStatusServicoNF", "NF3eRecepcaoEvento/NF3eRecepcaoEvento")]
    [DataRow(AutorizadorNF3e.PR, "NF3eRecepcaoSinc/NF3eRecepcao", "NF3eConsulta/NF3eConsultaNF", "NF3eStatusServico/NF3eStatusServicoNF", "NF3eRecepcaoEvento/NF3eRecepcaoEvento")]
    [DataRow(AutorizadorNF3e.MS, null, null, null, null)]
    [DataRow(AutorizadorNF3e.SVRS, null, null, null, null)]
    public void DadoAutorizadorQuandoObtidasUrlsEntaoContratoSoapDoWsdl(AutorizadorNF3e autorizador, string? recepcao, string? consulta, string? status, string? evento)
    {
        foreach (var ambiente in new[] { TipoAmbiente.Producao, TipoAmbiente.Homologacao })
        {
            // Act
            var urls = EnderecadorNF3e.ObterUrls(autorizador, ambiente);

            // Assert
            Assert.AreEqual(recepcao, Descrever(urls.ContratoRecepcao), "recepção " + ambiente);
            Assert.AreEqual(consulta, Descrever(urls.ContratoConsulta), "consulta " + ambiente);
            Assert.AreEqual(status, Descrever(urls.ContratoStatusServico), "status " + ambiente);
            Assert.AreEqual(evento, Descrever(urls.ContratoRecepcaoEvento), "evento " + ambiente);
        }
    }

    private static string? Descrever(NF3e.Classes.Servicos.ContratoSoapNF3e? contrato)
    {
        return contrato == null ? null : contrato.NomeServico + "/" + contrato.NomeOperacao;
    }

    [TestMethod("Dada SC, quando obtidas as URLs pela UF, então usa os webservices da SVRS e o QR Code da SEFAZ SC")]
    [DataRow(TipoAmbiente.Producao, "https://sat.sef.sc.gov.br/nf3e/consulta")]
    [DataRow(TipoAmbiente.Homologacao, "https://sathomologa.sef.sc.gov.br/nf3e/consulta")]
    public void DadaScQuandoObtidasUrlsEntaoSvrsComQrCodeDeSc(TipoAmbiente ambiente, string qrCode)
    {
        // Arrange
        var svrs = EnderecadorNF3e.ObterUrls(AutorizadorNF3e.SVRS, ambiente);

        // Act
        var urls = EnderecadorNF3e.ObterUrls(Estado.SC, ambiente);

        // Assert
        Assert.AreEqual(AutorizadorNF3e.SVRS, urls.Autorizador);
        Assert.AreEqual(svrs.NF3eRecepcao, urls.NF3eRecepcao);
        Assert.AreEqual(qrCode, urls.QrCode);
    }

    [TestMethod("Dada uma UF da SVRS, quando obtidas as URLs pela UF, então são as mesmas do autorizador SVRS")]
    [DataRow(Estado.SP)]
    [DataRow(Estado.RS)]
    [DataRow(Estado.GO)]
    public void DadaUfDaSvrsQuandoObtidasUrlsPelaUfEntaoIguaisAsDaSvrs(Estado uf)
    {
        // Arrange
        var esperado = EnderecadorNF3e.ObterUrls(AutorizadorNF3e.SVRS, TipoAmbiente.Producao);

        // Act
        var urls = EnderecadorNF3e.ObterUrls(uf, TipoAmbiente.Producao);

        // Assert
        Assert.AreEqual(AutorizadorNF3e.SVRS, urls.Autorizador);
        Assert.AreEqual(esperado.NF3eRecepcao, urls.NF3eRecepcao);
        Assert.AreEqual(esperado.QrCode, urls.QrCode);
    }

    [TestMethod("Dados os ambientes de produção e homologação, quando obtidas as URLs, então os hosts dos webservices diferem")]
    [DataRow(AutorizadorNF3e.MG)]
    [DataRow(AutorizadorNF3e.MS)]
    [DataRow(AutorizadorNF3e.MT)]
    [DataRow(AutorizadorNF3e.PR)]
    [DataRow(AutorizadorNF3e.SVRS)]
    public void DadosAmbientesQuandoObtidasUrlsEntaoHostsDiferem(AutorizadorNF3e autorizador)
    {
        // Arrange / Act
        var producao = EnderecadorNF3e.ObterUrls(autorizador, TipoAmbiente.Producao);
        var homologacao = EnderecadorNF3e.ObterUrls(autorizador, TipoAmbiente.Homologacao);

        // Assert
        Assert.AreNotEqual(new Uri(producao.NF3eRecepcao).Host, new Uri(homologacao.NF3eRecepcao).Host);
        Assert.IsTrue(producao.NF3eRecepcao.StartsWith("https://", StringComparison.Ordinal));
        Assert.IsTrue(homologacao.NF3eRecepcao.StartsWith("https://", StringComparison.Ordinal));
    }

    [TestMethod("Dado um autorizador desconhecido, quando obtidas as URLs, então lança ArgumentOutOfRangeException")]
    public void DadoAutorizadorDesconhecidoQuandoObtidasUrlsEntaoLancaExcecao()
    {
        // Arrange
        var autorizador = (AutorizadorNF3e)99;

        // Act / Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => EnderecadorNF3e.ObterUrls(autorizador, TipoAmbiente.Producao));
    }
}
