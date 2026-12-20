<script setup>
    defineProps({
        items: {
            type: Array,
            required: true
        }
    })

    const statusLabels = {
        New: 'Новая',
        InProgress: 'В работе',
        Closed: 'Закрыта',
        Cancelled: 'Отменена'
    }
</script>

<template>
    <div class="table-wrap">
        <table>
            <thead>
                <tr>
                    <th>Номер</th>
                    <th>Тема</th>
                    <th>Описание</th>
                    <th>Сетевое</th>
                    <th>Статус</th>
                </tr>
            </thead>
            <tbody>
                <tr v-if="items.length === 0">
                    <td colspan="5" class="empty">Заявок пока нет</td>
                </tr>
                <tr v-for="item in items" :key="item.id">
                    <td>{{ item.number }}</td>
                    <td>{{ item.title }}</td>
                    <!-- Важно: интерполяция {{ }}, а не v-html — защита от XSS -->
                    <td>{{ item.description }}</td>
                    <td>{{ item.siteId }}</td>
                    <td>{{ statusLabels[item.status] ?? item.status }}</td>
                </tr>
            </tbody>
        </table>
    </div>
</template>