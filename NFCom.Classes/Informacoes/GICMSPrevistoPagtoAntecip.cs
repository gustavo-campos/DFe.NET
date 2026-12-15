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
using System.Xml.Serialization;
using NFCom.Classes.Formatacao;

namespace NFCom.Classes.Informacoes
{
    /// <summary>gICMSPrevistoPagtoAntecip - Grupo utilizado exclusivamente na determinação da BC de IBS e CBS em cenários específicos de pagamento antecipado (NT 2026.004 v1.02, sem nº no MOC). Informar quando tpPagAnt = 1 ou 2 (o XSD documenta apenas 1) ou tpOperGov = 4. No XSD é uma opção do choice dos grupos ICMS (não é filho de ICMSSN).</summary>
    [Serializable]
    public class GICMSPrevistoPagtoAntecip
    {
        /// <summary>vICMSPrevisto - Valor do ICMS a incidir no momento do fornecimento futuro; sem ICMS devido, informar 0 (TDec_1302; NT 2026.004 v1.02, sem nº no MOC)</summary>
        [XmlIgnore]
        public decimal vICMSPrevisto { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSPrevisto"/>.</summary>
        [XmlElement("vICMSPrevisto")]
        public string ProxyvICMSPrevisto
        {
            get { return FormatacaoDecimal.Formatar(vICMSPrevisto, 2, 2, "vICMSPrevisto"); }
            set { vICMSPrevisto = FormatacaoDecimal.Ler(value); }
        }
    }
}
