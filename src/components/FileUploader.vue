<template>
    <div>
        <input type="file" @change="handleFile" />

        <input
               v-if="showComment"
               type="text"
               v-model="comment"
               placeholder="Commentaire"
               />

        <input 
               v-if="showDueDate"
               type="date"
               v-model="dueDate"
               />

        <button @click="upload">Upload</button>

        <div v-if="uploadedFile">
            <button @click="downloadFile">Download</button>
        </div>
    </div>
</template>

<script>
    import axios from "axios";

    export default {
        props: {
            showComment: { type: Boolean, default: false },
            showDueDate: { type: Boolean, default: false }
        },
        data() {
            return {
                selectedFile: null,
                comment: "",
                dueDate: null,
                uploadedFile: null
            };
        },
        methods: {
            handleFile(event) {
                this.selectedFile = event.target.files[0];
            },
            async upload() {
                console.log("upload");

                const formData = new FormData();
                formData.append("file", this.selectedFile);

                if (this.showComment && this.comment) {
                    formData.append("comment", this.comment);
                }

                if (this.showDueDate && this.dueDate) {
                    // convertir en ISO
                    const isoDate = new Date(this.dueDate).toISOString();
                    formData.append("dueDate", isoDate);
                }

                const response = await axios.post(
                    "https://localhost:7008/api/files",
                    formData
                );

                this.uploadedFile = response.data;
            },
            async downloadFile() {
                console.log(this.uploadedFile.id);
                const response = await axios.get(
                    `https://localhost:7008/api/files/download/${this.uploadedFile.id}`,
                    { responseType: "blob" }
                )

                const url = window.URL.createObjectURL(new Blob([response.data]));
                const link = document.createElement("a");
                link.href = url;
                link.setAttribute("download", this.uploadedFile.fileName);
                document.body.appendChild(link);
                link.click();
            }
        }
    };
</script>