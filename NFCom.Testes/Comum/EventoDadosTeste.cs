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
using DFe.Classes.Flags;
using NFCom.Classes.Flags;
using NFCom.Classes.Servicos.Evento;
using NFCom.Utils.Extensoes;

namespace NFCom.Testes.Comum;

/// <summary>
/// Monta eventos de cancelamento da NFCom (tpEvento 110111) para os testes.
/// </summary>
internal static class EventoDadosTeste
{
    /// <summary>Chave da NFCom cancelada nos testes (emitente do RS).</summary>
    public const string Chave = "43261212345678000190620010000000011000000010";

    /// <summary>Justificativa válida (15 a 255 caracteres).</summary>
    public const string JustificativaValida = "Cancelamento por erro de digitacao na fatura";

    /// <summary>Monta o evento de cancelamento, sem Id e sem assinatura.</summary>
    /// <param name="xJust">Justificativa do cancelamento.</param>
    /// <returns>O evento.</returns>
    public static EventoNFCom Cancelamento(string xJust = JustificativaValida)
    {
        return new EventoNFCom
        {
            versao = "1.00",
            infEvento = new InfEventoNFCom
            {
                cOrgao = "43",
                tpAmb = TipoAmbiente.Homologacao,
                CNPJ = "12345678000190",
                chNFCom = Chave,
                dhEvento = new DateTimeOffset(2026, 12, 15, 11, 0, 0, TimeSpan.FromHours(-3)),
                TipoEvento = TipoEventoNFCom.Cancelamento,
                nSeqEvento = 1,
                detEvento = new DetEventoNFCom
                {
                    versaoEvento = "1.00",
                    Evento = new EvCancNFCom { nProt = RetornosSefazTeste.NumeroProtocolo, xJust = xJust }
                }
            }
        };
    }

    /// <summary>Monta o evento de cancelamento com Id gerado e assinado com o certificado de teste.</summary>
    /// <param name="xJust">Justificativa do cancelamento.</param>
    /// <returns>O evento assinado.</returns>
    public static EventoNFCom CancelamentoAssinado(string xJust = JustificativaValida)
    {
        var evento = Cancelamento(xJust);
        evento.GerarId();
        evento.Assinar(CertificadoTeste.Certificado);
        return evento;
    }
}
