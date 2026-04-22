<?
include ('include/conn.php');
include ('include/kutuphane.php');

?>
<HTML>
<HEAD>
<meta name="viewport" content="width=device-width, initial-scale=1, minimum-scale=1, maximum-scale=1">
<META NAME="Author" CONTENT="Faydam Yazilim">
<meta http-equiv="Content-Language" content="tr">
<meta http-equiv="Content-Type" content="text/html; charset=windows-1254">
<meta http-equiv="Content-Type" content="text/html; charset=iso-8859-9">
<META HTTP-EQUIV="cache-control" CONTENT="no-cache">
<META NAME="Pragma" CONTENT="no-cache">
<?
	if ($amac == "1"){
?>
<META HTTP-EQUIV="Refresh" CONTENT="60">
<?
	}
?>
<TITLE>RSS 2009 (Resis PDA v2.8)</TITLE>
<style type="text/css">


.ana_sayfa {  background-repeat: no-repeat; background-image: url(resim/fayda_fon2.png)}
.satir {background-color: #FCFCFC;font-size: 22px;}
.satir_2 {background-color: #EEEEEE;font-size: 22px;}
.satir_3 {background-color: #DDDEEE;font-size: 22px;}
.satir_4 {background-color: #FFFFCA;font-size: 22px;}
.satir_5 {background-color: #B5F7DC;font-size: 22px;}
.satir_6 {background-color: #FFDDDD;font-size: 22px;}
.satir_7 {background-color: #DDFFFF;font-size: 22px;}
.satir_baslik {background-color: #EBFAE2;font-weight: bold}
.satir_uyari {background-color: #FCFCFC;color: #FF0000;}

.baslik{  font-family: Verdana,Arial, Helvetica; font-size: 22px; color: #800040;font-style: italic}
.metin{  font-family: Verdana,Arial, Helvetica; font-size: 22px; color: #000000;}
.uyari{  font-family: Verdana,Arial, Helvetica; font-size: 22px; color: #FF0000; font-weight: bold}
.kucuk{  font-family: Verdana,Arial, Helvetica; font-size: 22px;}

input {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 22px; color: #000000; border: 1px #C0C0C0 solid}
select {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 22px; color: #000000;}
textarea {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 22px; color: #000000; border: 1px #C0C0C0 solid}
.submit {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 22px; color: #000000;background-color: #CCCCCC; border: 1px #000000 solid}

A:link, A:visited, A:active {text-decoration: none; color:#000000;font-weight: bold;font-size:15px;font-family: Verdana,Arial, Helvetica}
A:hover {text-decoration: none; color:#C00000;text-decoration: underline;font-size: 15px;font-family: Verdana, Arial, Helvetica}

.a_kucuk:link 	{ text-decoration: none;	font-weight: normal; font-size: 22px; }
.a_kucuk:hover 	{ text-decoration: none;	font-weight: normal; font-size: 22px; }
.a_kucuk:visited { text-decoration: none;	font-weight: normal; font-size: 22px; }
.a_kucuk:active 	{ text-decoration: none;	font-weight: normal; font-size: 22px; }

.hand {  cursor: hand};
.bilgi {  cursor: help};

tree {
        font-family: Verdana, Geneva, Arial, Helvetica, sans-serif;
        font-size: 11px;
}

tree a {
        color: #000;
        text-decoration: none;
}
img {border: 0px;}


DIV.ust_baslik {
	POSITION: absolute;
	WIDTH: 100%;
};
DIV.clas_alt {
	LEFT: 0px;
	POSITION: absolute;
	WIDTH: 55px;
};
#bas_icerik {
	HEIGHT: 300px;
	LEFT: 5px;
	POSITION: relative;
	TOP: 0px;
	WIDTH: 55px;
};

BODY {
        font-family :Verdana, Arial, sans-serif ;
        font-size : 15px;
};
TABLE {
        font-family :Verdana, Arial, sans-serif ;
        font-size : 15px;
};

</style>
<SCRIPT TYPE="Text/JavaScript" SRC="include/js.js"></SCRIPT>
</HEAD>
<BODY bgcolor="#FFFFFF" leftmargin="0" rightmargin="0" topmargin="0" bottommargin="0" CLASS="metin">