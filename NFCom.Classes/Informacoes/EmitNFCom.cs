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
using NFCom.Classes.Flags;

namespace NFCom.Classes.Informacoes
{
    /// <summary>#24 - emit - Identificação do Emitente do documento fiscal.</summary>
    [Serializable]
    public class EmitNFCom
    {
        /// <summary>#25 - CNPJ - CNPJ do emitente (informar zeros não significativos; aceita CNPJ alfanumérico)</summary>
        [XmlElement("CNPJ")]
        public string CNPJ { get; set; }

        /// <summary>#26 - IE - Inscrição Estadual do emitente</summary>
        [XmlElement("IE")]
        public string IE { get; set; }

        /// <summary>#27 - IEUFDest - Inscrição Estadual Virtual do emitente na UF de Destino da partilha (IE Virtual) (opcional)</summary>
        [XmlElement("IEUFDest")]
        public string IEUFDest { get; set; }

        /// <summary>#28 - CRT - Código do Regime Tributário: 1 - Simples Nacional; 2 - Simples Nacional, excesso sublimite; 3 - Regime Normal</summary>
        [XmlElement("CRT")]
        public RegimeTributarioNFCom CRT { get; set; }

        /// <summary>#29 - xNome - Razão social ou Nome do emitente</summary>
        [XmlElement("xNome")]
        public string xNome { get; set; }

        /// <summary>#30 - xFant - Nome fantasia do emitente (opcional)</summary>
        [XmlElement("xFant")]
        public string xFant { get; set; }

        /// <summary>#31 - enderEmit - Endereço do emitente (ver <see cref="EnderecoEmitente"/>)</summary>
        [XmlElement("enderEmit")]
        public EnderecoEmitente enderEmit { get; set; }

        /// <summary>#1 (NT 2026.002 v1.01a, seção 6) - ISUFEmit - Inscrição do emitente na Suframa (8-9 posições; opcional; obrigatória nas operações com alíquota zero da CBS dos arts. 451 e 466 da LC 214/25)</summary>
        [XmlElement("ISUFEmit")]
        public string ISUFEmit { get; set; }

        /// <summary>#1 (NT 2026.005 v1.01, seção 3) - tpRegimeIBSCBS - Tipo de Regime de Apuração do IBS e da CBS (opcional)</summary>
        [XmlElement("tpRegimeIBSCBS")]
        public TipoRegimeApuracaoIBSCBS? tpRegimeIBSCBS { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="tpRegimeIBSCBS"/> deve ser serializado.</summary>
        public bool tpRegimeIBSCBSSpecified { get { return tpRegimeIBSCBS.HasValue; } }
    }
}
