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

    function assigneeLabel(item) {
        if (!item.assigneeUserId) return 'не назначен'
        return item.assigneeUserName || `id ${item.assigneeUserId}`
    }
</script>

<template>
    <div class="table-wrap">
        <table>
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Номер</th>
                    <th>Тема</th>
                    <th>Описание</th>
                    <th>Сетевое</th>
                    <th>Исполнитель</th>
                    <th>Статус</th>
                </tr>
            </thead>
            <tbody>
                <tr v-if="items.length === 0">
                    <td colspan="7" class="empty">Заявок пока нет</td>
                </tr>
                <tr v-for="item in items" :key="item.id">
                    <td>{{ item.id }}</td>
                    <td>{{ item.number }}</td>
                    <td>{{ item.title }}</td>
                    <td>{{ item.description }}</td>
                    <td>{{ item.siteId }}</td>
                    <td>{{ assigneeLabel(item) }}</td>
                    <td>{{ statusLabels[item.status] ?? item.status }}</td>
                </tr>
            </tbody>
        </table>
    </div>
</template>