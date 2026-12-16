

document.querySelector("[add]").addEventListener("click",(e)=>{

    e.stopPropagation();

    bootbox.confirm({
        message: "Deseja adicionar este item a sua lista ? 🤔",
        buttons: {
            confirm: {
                label: 'Sim',
                className: 'btn-success'
            },
            cancel: {
                label: 'Não',
                className: 'btn-danger'
            }
        },
        callback: function (result) {
            
            

            if(result){


                var dialog = bootbox.dialog({
                    message: '<p class="text-center mb-0"><i class="fa fa-spin fa-cog"></i> Loading...</p>',
                    closeButton: false
                });

                let formData = new FormData();
                formData.append("itemId", document.querySelector("#Id").value )
                formData.append("type", type)
                            
                            
              SendFecthRequest("AddList","POST",formData,(result)=>{
    
                if(result.success)
                    toastr.success("Item adicionado 😙 ")
                else
                    toastr.info(result.message);
    
              },null,()=>{
                  setTimeout(o=>dialog.modal("hide"),500)
              
              })
            }
    

        }
    });

    
})



