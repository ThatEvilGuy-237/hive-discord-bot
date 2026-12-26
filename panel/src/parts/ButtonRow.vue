<template>
  <div class="row"><slot /></div>
</template>

<style scoped>
.row {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

@media (max-width: 599px) {
  .row {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  .row > :deep(.push) {
    padding-inline: 10px;
  }

  .row > :deep(.push:first-child:not(:nth-last-child(2))),
  .row > :deep(.push:last-child:nth-child(even):nth-last-child(1):not(:nth-child(2))) {
    grid-column: 1 / -1;
  }
}
</style>
