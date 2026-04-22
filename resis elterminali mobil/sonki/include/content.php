<?
session_start();
//---------------izin baþla
if (!$HTTP_SESSION_VARS['user_id']>0)
{
header ('Location:index.php');
};
//---------------izin bitti
include ('index_head.php');
?>