<?php
if (isset($_POST['uploadBtn'])){
    $target_dir = "../../uploads/";
    $target_file = $target_dir . basename($_FILES["file"]["name"]);
    $uploadOk = true;

    if (file_exists($target_file)) {
        echo "Sorry, file already exists.";
        $uploadOk = false;
    }

    if ($uploadOk){
        if (move_uploaded_file($_FILES["file"]["tmp_name"], $target_file)){
            echo "The file ". htmlspecialchars( basename( $_FILES["file"]["name"])). " has been uploaded.";
        }else{
            echo "Sorry, there was an error uploading your file.";
        }
    }else{
        header("location:./file_upload.php");
        exit;
    }
}else{
    header("location:./file_upload.php");
    exit;
}
?>