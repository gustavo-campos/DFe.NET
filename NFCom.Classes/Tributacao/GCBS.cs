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
    /// <summary>#31 (NT 2026.002 v1.01a seção 5) - gCBS - Grupo de informações da CBS (grupo interno de TCIBS).</summary>
    [Serializable]
    public class GCBS
    {
        /// <summary>#32 (NT 2026.002 v1.01a seção 5) - pCBS - Alíquota da CBS, em percentual (TDec_0302_04RTC)</summary>
        [XmlIgnore]
        public decimal pCBS { get; set; }

        /// <summary>Proxy de serialização de <see cref="pCBS"/>.</summary>
        [XmlElement("pCBS")]
        public string ProxypCBS
        {
            get { return FormatacaoDecimal.Formatar(pCBS, 2, 4, "pCBS"); }
            set { pCBS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#33 (NT 2026.002 v1.01a seção 5) - gDif - Grupo de campos do diferimento (TDif; opcional) (ver <see cref="Dif"/>)</summary>
        [XmlElement("gDif")]
        public Dif gDif { get; set; }

        /// <summary>#36 (NT 2026.002 v1.01a seção 5) - gDevTrib - Grupo de informações da devolução do tributo (TDevTrib; opcional) (ver <see cref="DevTrib"/>)</summary>
        [XmlElement("gDevTrib")]
        public DevTrib gDevTrib { get; set; }

        /// <summary>#39 (NT 2026.002 v1.01a seção 5) - gRed - Grupo de informações da redução de alíquota (TRed; opcional) (ver <see cref="Red"/>)</summary>
        [XmlElement("gRed")]
        public Red gRed { get; set; }

        /// <summary>#42 (NT 2026.002 v1.01a seção 5) - gALCZFMCBS - Grupo de operações em áreas incentivadas (ALC/ZFM) com alíquota zero da CBS, arts. 451 e 466 da LC 214/2025 (TALCZFMCBS; opcional) (ver <see cref="ALCZFMCBS"/>)</summary>
        [XmlElement("gALCZFMCBS")]
        public ALCZFMCBS gALCZFMCBS { get; set; }

        /// <summary>#45 (NT 2026.002 v1.01a seção 5) - vCBS - Valor da CBS (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vCBS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCBS"/>.</summary>
        [XmlElement("vCBS")]
        public string ProxyvCBS
        {
            get { return FormatacaoDecimal.Formatar(vCBS, 2, 2, "vCBS"); }
            set { vCBS = FormatacaoDecimal.Ler(value); }
        }
    }
}
