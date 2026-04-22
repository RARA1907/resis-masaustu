<?
############## SABÝTLER BAÞLA ##############
$method='post';
$zaman_asimi = 300; // sn
//$kmethod = 5;
############## SABÝTLER BÝTTÝ ##############
function mssql_insert_id() {
	$id = false;
	$res = mssql_query('SELECT @@identity AS id');
	if ($row = mssql_fetch_row($res)) {
		$id = trim($row[0]);
	}
	mssql_free_result($res);
	return $id;
}

//------------------------------------------------------------------------
function masa_varmi($f_masa_id)
{
	global $tablo_bilgi;
	
	$f_masa_sorgusu=mssql_query("SELECT * FROM masa_tbl WHERE masa_id = '$f_masa_id'");
	$f_masa=mssql_fetch_array($f_masa_sorgusu);
	if ($f_masa == false)
	{
		$tablo_bilgi = "[$f_masa_id] ID Numaralý Masa Kayýtlý Deðil";
		$ust_menu = "<a href='index.php'><img src='resim/nokta_kirmizi.gif'>Kat Seç</a>";
		
		tablo_ust('',"$ust_menu <hr> Uyarý",'340','1');
		tablo_alt('<a onClick="return confirm(\'Oturumu kapatmak istediginize emin misiniz?\');" href="logout.php"><img src="resim/kapa.png"> Oturumu Kapat</a>','1');
	
		die();
	}
}
//------------------------------------------------------------------------
function adisyon_varmi($f_adisyon_no)
{
	global $tablo_bilgi;
	
	if ($f_adisyon_no != "-1")
	{
		$f_adisyon_sorgusu=mssql_query("SELECT * FROM sip_detay_tbl WHERE sip_detay_adisyon_no = '$f_adisyon_no'");
		$f_adisyon=mssql_fetch_array($f_adisyon_sorgusu);
		if ($f_adisyon == false)
		{
			$tablo_bilgi = "[$f_adisyon_no] ID Numaralý Adisyon Kayýtlý Deðil";
			$ust_menu = "<a href='index.php'><img src='resim/nokta_kirmizi.gif'>Kat Seç</a>";
			
			tablo_ust('',"$ust_menu <hr> Uyarý",'340','1');
			tablo_alt('<a onClick="return confirm(\'Oturumu kapatmak istediginize emin misiniz?\');" href="logout.php"><img src="resim/kapa.png"> Oturumu Kapat</a>','1');
		
			die();
		}
	}
}
//------------------------------------------------------------------------
function kategori_ad_bul($kategori_id)
{
	$sql = "SELECT * FROM kategori WHERE Kategori_id = '$kategori_id'";
	$katgr_sorgusu=mssql_query($sql);
	
	$kategori_adi = mssql_result($katgr_sorgusu,0,'Kategori_Ad');
	echo $kategori_adi;
}
//------------------------------------------------------------------------
function con2mssql($date) {   $date = explode("-",$date);  if ($date[0]<=9) { $date[0]="0".$date[0]; }  if ($date[1]<=9) { $date[1]="0".$date[1]; }  $date = array($date[2], $date[1], $date[0]);  return $n_date=implode("-", $date); }
//--
function son_islem_zaman_guncelle($kullanici_id, $zaman)
{
	$tarr = date("Y-m-d");
	
	
	//$sql = "INSERT kullanici SET kullanici_son_islem_zaman='$tarr' WHERE kullanici_id='$kullanici_id' ";

	//mssql_query($sql) or die(mssql_get_last_message());
	
}
//------------------------------------------------------------------------
function para($miktar)
{
$miktar=str_replace(',', '.',$miktar);
$yer=strpos($miktar,".");
if (is_int($yer))
{
//virgül var týrs
$bas_miktar=substr($miktar,0,$yer);
$son_miktar=substr($miktar,$yer+1,2);
if (strlen($son_miktar)=='1')
{
$son_miktar=$son_miktar.'0';
};

$birlesme=number_format($bas_miktar, 0, chr(46), ",").".".$son_miktar;
}
else
{
$birlesme=number_format($miktar, 0, chr(46), ",").'.00';
};
echo $birlesme;
};
//------------------------------------------------------------------------
function saat_goster($saat)
{
echo substr($saat,10,9);
};
//------------------------------------------------------------------------
//bu fonksyiyon adres bardan giriþlerdeki hatalar yakalanýr
function hata($degisken)
{
global $HTTP_POST_VARS,$HTTP_GET_VARS,$HTTP_SESSION_VARS;
if (strlen($HTTP_POST_VARS["$degisken"])==0 and strlen($HTTP_GET_VARS["$degisken"])==0 AND strlen($HTTP_SESSION_VARS["$degisken"])==0)
{
?>
<style type="text/css">
<!--
.style3 {font-size: 18px}
-->
</style>
<div class="uyari">HATA !!!</div><?
exit();
};
};
//------------------------------------------------------------------------
function tablo_ust($resim,$baslik,$width,$cols)
{
//açýklama ekraný için sessionlar tanýmlanýr
global $tablo_bilgi;
?>
<table width="100%" border="1" align="center" cellpadding="3" cellspacing="1" bordercolor="#3399CC" bordercolorlight="#C0C0C0" bordercolordark="#C0C0C0" bgcolor="#CCCCCC" class="metin">
<tr bgcolor="#EEEEEE">
<td colspan="<?=$cols?>" bgcolor="#FFCC00" class="baslik"  >
<?
if (strlen($resim)>0)
{
?>
<img src="resim/<?=$resim?>.gif">
<?
};
?>
<STRONG>
<?=$baslik?>
</STRONG></td>
</tr>
  <?
  
//bilgi kontrolü baþladý
  if (strlen($tablo_bilgi)>0)
  {
  ?>
  <tr bgcolor="#F1FF77">
  <td colspan="<?=$cols?>" valign="middle" bordercolor="#000000" bgcolor="#CCCCCC"><span class="style3">&nbsp<img src="resim/ampul.jpg"><b>
    <?=$tablo_bilgi?>
  </b><b>  </b></span></td>
  </tr>
  <?
  $tablo_bilgi_2='';
  session_unregister("tablo_bilgi");
  };
//bilgi kontrolü bitti
};
//------------------------------------------------------------------------
function tablo_alt($metin,$cols)
{
if (strlen($metin)==0){$metin="&nbsp";};
if ($metin=='close'){$metin='<span class="hand" onclick="window.close()"><img src="resim/kapat.gif"> <b>KAPAT</b></span>';};
?>
<tr class="satir_2">
<td colspan="<?=$cols?>" align="center" bgcolor="#FFFFCC">
<?=$metin?></td>
</tr>
</table>
<?
};
//------------------------------------------------------------------------
function zebra()
{
//zebra fonksiyonunda yer alan tr de class="satir" kullanýlmaz
global $sayi,$zebra_sayaci_ozel;
$zebra_sayaci_ozel++;
if ($zebra_sayaci_ozel%2!=0)
{
//echo "onClick=\"bgColor='#FFFFC0'\" onMouseOver=\"bgColor='#FFEEEE'\" onMouseOut=\"bgColor='#FFFFFF'\" bgColor='#FFFFFF'";
echo "
bgcolor='FFFFFF'
";
}
else
{
echo "
bgcolor='E7E7E7'
";
//echo "onClick=\"bgColor='#FFFFC0'\" onMouseOver=\"bgColor='#FFDDDD'\" onMouseOut=\"bgColor='#E7E7E7'\" bgColor='#E7E7E7'";}
};
};
