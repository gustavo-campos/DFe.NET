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
namespace NFAg.Testes.Comum;

/// <summary>
/// Retornos dos webservices da NFAg usados como fixtures, montados no formato dos XSDs do pacote
/// PL_NFAg_NT2026.004 RTC_1.02 (retNFAg, retConsStatServNFAg, retConsSitNFAg, retEventoNFAg) e com os códigos e
/// mensagens do MOC da NFAg (Visão Geral 1.00l e Anexo I 1.00l). Não são respostas capturadas do autorizador.
/// </summary>
internal static class RetornosSefazTeste
{
    /// <summary>retConsStatServNFAg da SVRS (homologação), com tMed e dhRetorno.</summary>
    public const string StatusServicoComRetorno =
        "<retConsStatServNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>RS20261215100000</verAplic><cStat>107</cStat><xMotivo>Serviço em Operação</xMotivo><cUF>43</cUF><dhRecbto>2026-12-15T09:35:12-03:00</dhRecbto><tMed>1</tMed><dhRetorno>2026-12-15T09:35:12-03:00</dhRetorno></retConsStatServNFAg>";

    /// <summary>retConsStatServNFAg da SVRS (homologação), sem dhRetorno e com espaço ao final do xMotivo.</summary>
    public const string StatusServico =
        "<retConsStatServNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>RS20261215100000</verAplic><cStat>107</cStat><xMotivo>Serviço em Operação </xMotivo><cUF>43</cUF><dhRecbto>2026-12-15T09:35:13-03:00</dhRecbto><tMed>1</tMed></retConsStatServNFAg>";

    /// <summary>Chave da NFAg do retorno de rejeição.</summary>
    public const string ChaveRejeicao = "43261212345678000190750010000000021000000022";

    /// <summary>retNFAg com rejeição 203 (regra G14 do Anexo I: emissor não habilitado), com protocolo sem nProt.</summary>
    public const string Rejeicao =
        "<retNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"><tpAmb>2</tpAmb><cUF>43</cUF><verAplic>RS20261215100000</verAplic><cStat>203</cStat><xMotivo>Rejeição: Emissor não habilitado para emissão da NFAg</xMotivo><protNFAg versao=\"1.00\"><infProt><tpAmb>2</tpAmb><verAplic>RS20261215100000</verAplic><chNFAg>43261212345678000190750010000000021000000022</chNFAg><dhRecbto>2026-12-15T09:36:31-03:00</dhRecbto><digVal>2FJZQCV9wYNPoBhgq/ud6AL6o20=</digVal><cStat>203</cStat><xMotivo>Rejeição: Emissor não habilitado para emissão da NFAg</xMotivo></infProt></protNFAg></retNFAg>";

    /// <summary>Protocolo de autorização usado nos retornos montados.</summary>
    public const string NumeroProtocolo = "4432600000000001";

    /// <summary>Monta um retNFAg com protocolo para a chave e o cStat informados.</summary>
    /// <param name="chave">Chave da NFAg.</param>
    /// <param name="cStat">cStat do protocolo e do retorno.</param>
    /// <param name="xMotivo">Motivo.</param>
    /// <returns>O XML do retNFAg.</returns>
    public static string RetNFAg(string chave, int cStat = 100, string xMotivo = "Autorizado o Uso da NFAg")
    {
        return "<retNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"><tpAmb>2</tpAmb><cUF>43</cUF><verAplic>RS20261215100000</verAplic>"
             + "<cStat>" + cStat + "</cStat><xMotivo>" + xMotivo + "</xMotivo><protNFAg versao=\"1.00\"><infProt><tpAmb>2</tpAmb><verAplic>RS20261215100000</verAplic>"
             + "<chNFAg>" + chave + "</chNFAg><dhRecbto>2026-12-15T10:31:00-03:00</dhRecbto><nProt>" + NumeroProtocolo + "</nProt><digVal>2FJZQCV9wYNPoBhgq/ud6AL6o20=</digVal>"
             + "<cStat>" + cStat + "</cStat><xMotivo>" + xMotivo + "</xMotivo></infProt></protNFAg></retNFAg>";
    }

    /// <summary>Monta um retEventoNFAg para a chave, o tipo de evento e o cStat informados.</summary>
    /// <param name="chave">Chave da NFAg.</param>
    /// <param name="cStat">cStat do registro do evento.</param>
    /// <param name="tpEvento">Código do tipo de evento.</param>
    /// <param name="cOrgao">Órgão que registrou o evento.</param>
    /// <returns>O XML do retEventoNFAg.</returns>
    public static string RetEventoNFAg(string chave, int cStat = 135, string tpEvento = "110111", string cOrgao = "43")
    {
        var registrado = cStat == 134 || cStat == 135 || cStat == 136;
        var motivo = registrado ? "Evento registrado e vinculado a NFAg" : "Rejeição: Prazo de cancelamento superior ao previsto na legislação";
        return "<retEventoNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"><infEvento><tpAmb>2</tpAmb><verAplic>RS20261215100000</verAplic>"
             + "<cOrgao>" + cOrgao + "</cOrgao><cStat>" + cStat + "</cStat><xMotivo>" + motivo + "</xMotivo><chNFAg>" + chave + "</chNFAg><tpEvento>" + tpEvento + "</tpEvento>"
             + (registrado ? "<xEvento>Cancelamento</xEvento><nSeqEvento>1</nSeqEvento><dhRegEvento>2026-12-15T11:00:00-03:00</dhRegEvento><nProt>4432600000000002</nProt>" : string.Empty)
             + "</infEvento></retEventoNFAg>";
    }
}
