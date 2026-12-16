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
using System.Collections.Generic;
using System.Xml.Serialization;
using NFCom.Classes.Flags;
using NFCom.Classes.Formatacao;

namespace NFCom.Classes.Tributacao
{
    /// <summary>gCompraGov - Grupo de Compras Governamentais do ide (TCompraGovReduzido do DFeTiposBasicos; NT 2025.001 v1.14a seção 6, sem nº na NT).</summary>
    [Serializable]
    public class CompraGovReduzido
    {
        /// <summary>tpEnteGov - Tipo de ente governamental (administração pública direta e suas autarquias e fundações): 1 - União; 2 - Estados; 3 - Distrito Federal; 4 - Municípios; 5 - Consórcio Público; 6 - Comitê Gestor do IBS (NT 2025.001 v1.14a seção 6)</summary>
        [XmlElement("tpEnteGov")]
        public TipoEnteGovernamental tpEnteGov { get; set; }

        /// <summary>pRedutor - Percentual de redução de alíquota em compra governamental, LC 214/25 art. 472 (TDec_0302_04RTC; NT 2025.001 v1.14a seção 6)</summary>
        [XmlIgnore]
        public decimal pRedutor { get; set; }

        /// <summary>Proxy de serialização de <see cref="pRedutor"/>.</summary>
        [XmlElement("pRedutor")]
        public string ProxypRedutor
        {
            get { return FormatacaoDecimal.Formatar(pRedutor, 2, 4, "pRedutor"); }
            set { pRedutor = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>tpOperGov - Tipo da operação com ente governamental (NT 2025.001 v1.14a seção 6)</summary>
        [XmlElement("tpOperGov")]
        public TipoOperacaoGovernamental tpOperGov { get; set; }

        /// <summary>refDFeAnt - Chave de acesso do documento fiscal anterior (0-99): informar para tpOperGov 2 (uma chave) e 3 (múltiplas), vedado para 1 e 4; emitente com o mesmo CNPJ base (NT 2025.001 v1.14a seção 6)</summary>
        [XmlElement("refDFeAnt")]
        public List<string> refDFeAnt { get; set; }
    }
}
