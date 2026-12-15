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

namespace NFCom.Classes.Tributacao
{
    /// <summary>gTotalSN - Tipo dados de totais do Simples Nacional (TTotalSN do DFeTiposBasicos; #13 do evento evTribSN, NT 2026.005 v1.01 seção 8).</summary>
    [Serializable]
    public class TotalSN
    {
        /// <summary>#14 (NT 2026.005 v1.01 seção 8) - vRBSNTot - Valor total da receita bruta do Simples Nacional, somatório dos valores atribuídos aos itens do DFe (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vRBSNTot { get; set; }

        /// <summary>Proxy de serialização de <see cref="vRBSNTot"/>.</summary>
        [XmlElement("vRBSNTot")]
        public string ProxyvRBSNTot
        {
            get { return FormatacaoDecimal.Formatar(vRBSNTot, 2, 2, "vRBSNTot"); }
            set { vRBSNTot = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#15 (NT 2026.005 v1.01 seção 8) - vIBSSNTot - Valor total do IBS devido pelo Simples Nacional apurado no documento (TDec1302RTC; opcional)</summary>
        [XmlIgnore]
        public decimal? vIBSSNTot { get; set; }

        /// <summary>Proxy de serialização de <see cref="vIBSSNTot"/>.</summary>
        [XmlElement("vIBSSNTot")]
        public string ProxyvIBSSNTot
        {
            get { return FormatacaoDecimal.Formatar(vIBSSNTot, 2, 2, "vIBSSNTot"); }
            set { vIBSSNTot = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#16 (NT 2026.005 v1.01 seção 8) - vIBSSNtotPendSusp - Valor total do IBS devido pelo Simples Nacional com apropriação pendente ou exigibilidade suspensa (TDec1302RTC; opcional)</summary>
        [XmlIgnore]
        public decimal? vIBSSNtotPendSusp { get; set; }

        /// <summary>Proxy de serialização de <see cref="vIBSSNtotPendSusp"/>.</summary>
        [XmlElement("vIBSSNtotPendSusp")]
        public string ProxyvIBSSNtotPendSusp
        {
            get { return FormatacaoDecimal.Formatar(vIBSSNtotPendSusp, 2, 2, "vIBSSNtotPendSusp"); }
            set { vIBSSNtotPendSusp = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#17 (NT 2026.005 v1.01 seção 8) - vCBSSNTot - Valor total da CBS devida pelo Simples Nacional apurada no documento (TDec1302RTC; opcional)</summary>
        [XmlIgnore]
        public decimal? vCBSSNTot { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCBSSNTot"/>.</summary>
        [XmlElement("vCBSSNTot")]
        public string ProxyvCBSSNTot
        {
            get { return FormatacaoDecimal.Formatar(vCBSSNTot, 2, 2, "vCBSSNTot"); }
            set { vCBSSNTot = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#18 (NT 2026.005 v1.01 seção 8) - vCBSSNtotPendSusp - Valor total da CBS devida pelo Simples Nacional com apropriação pendente ou exigibilidade suspensa (TDec1302RTC; opcional)</summary>
        [XmlIgnore]
        public decimal? vCBSSNtotPendSusp { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCBSSNtotPendSusp"/>.</summary>
        [XmlElement("vCBSSNtotPendSusp")]
        public string ProxyvCBSSNtotPendSusp
        {
            get { return FormatacaoDecimal.Formatar(vCBSSNtotPendSusp, 2, 2, "vCBSSNtotPendSusp"); }
            set { vCBSSNtotPendSusp = FormatacaoDecimal.LerOpcional(value); }
        }
    }
}
